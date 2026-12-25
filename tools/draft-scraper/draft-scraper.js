const axios = require('axios');
const { JSDOM } = require('jsdom');
const fs = require('fs');
const createCsvWriter = require('csv-writer').createObjectCsvWriter;

const BASE_URL = 'https://screendrafts.fandom.com';
const START_URL = `${BASE_URL}/wiki/Category:Episodes`;

const CSV_PATH = 'episodes.csv';
const LOG_PATH = 'scrape_log.txt';
const MAX_RETRIES = 3;
const ELEMENT_NODE = 1;
const TEXT_NODE = 3;

const csvWriter = createCsvWriter({
   path: CSV_PATH,
   header: [
      { id: 'title', title: 'Title' },
      { id: 'url', title: 'URL' },
      { id: 'description', title: 'Description' }
   ],
   append: fs.existsSync(CSV_PATH),
});

async function delay(ms) {
   return new Promise(resolve => setTimeout(resolve, ms));
}

function logMessage(message) {
   const entry = `[${new Date().toISOString()}] ${message}`;
   console.log(entry);
   fs.appendFileSync(LOG_PATH, `${entry}\n`);
}

function loadPreviouslyScrapedUrls() {
   if (!fs.existsSync(CSV_PATH)) return new Set();
   const data = fs.readFileSync(CSV_PATH, 'utf8');
   return new Set(
      data
         .split('\n')
         .slice(1) // Skip header
         .map((line) => line.split(',')[1]?.trim())
         .filter((url) => url && url.startsWith("http"))
   );
}

async function getAllEpisodeUrls() {
   let nextUrl = START_URL;
   const episodeUrls = new Set();
   const previouslyScrapedUrls = loadPreviouslyScrapedUrls();

   while (nextUrl) {
      logMessage(`Fetching: ${nextUrl}`);
      try {
         const response = await axios.get(nextUrl);
         const { document } = new JSDOM(response.data).window;

         document.querySelectorAll('a.category-page__member-link').forEach((element) => {
            const href = element.getAttribute('href');
            if (href && href.startsWith('/wiki/')) {
               const fullUrl = `${BASE_URL}${href}`;
               if (!previouslyScrapedUrls.has(fullUrl)) {
                  episodeUrls.add(fullUrl);
               }
            }
         });

         const nextLink = document.querySelector('.category-page__pagination-next')?.getAttribute('href');
         nextUrl = nextLink ? new URL(nextLink, BASE_URL).href : null;

      } catch (error) {
         logMessage(`Error fetching ${nextUrl}: ${error.message}`);
         nextUrl = null; // Stop on error
      }

      await delay(100); // Rate limiting
   }

   return [...episodeUrls];
}

async function scrapeEpisodeProfile(url, retries = 0) {
   try {
      logMessage(`Scraping profile: ${url}`);
      const { data: html } = await axios.get(url);
      const { document } = new JSDOM(html).window;

      const title = document.querySelector('h1.page-header__title')?.textContent.trim() ?? '';
      const container = document.querySelector('.mw-parser-output');

      let description = [];
      let currentParagraph = [];
      let seenAside = false;
      let stopText = "The following films were drafted";

      for (let i = 0; i < container.childNodes.length; i++) {
         const node = container.childNodes[i];

         // Skip until we see the <aside>
         if (!seenAside) {
            if (node.localName === "aside") {
               seenAside = true;
            }
            continue;
         }

         // Stop if this is a <p> with the "stop text"
         if (
            node.localName === "p" &&
            node.textContent.trim().startsWith(stopText)
         ) {
            break;
         }

         // Paragraphs after the aside and before stop marker
         if (node.localName === "p") {
            const text = node.textContent.trim();
            if (text) {
               description.push(text);
            }
            continue;
         }

         // Inline nodes after <aside> and before first <p>
         if (node.nodeType === TEXT_NODE) {
            currentParagraph.push(node.data.trim());
         } else if (node.nodeType === ELEMENT_NODE && !["script", "style"].includes(node.localName)) {
            const text = node.textContent.trim();
            const isBold = node.localName === "b" || node.localName === "strong";
            currentParagraph.push(isBold ? `**${text}**` : text);
         }
      }

      // Add collected inline text as a paragraph, if any
      const inlineParagraph = currentParagraph.join(" ").replace(/\s+/g, " ").trim();
      if (inlineParagraph) {
         description.unshift(inlineParagraph);
      }

      const episodeData = {
         title,
         url,
         description: description.join("\n\n"),
      };

      logMessage(`Scraped: ${title} - ${url}`);
      await csvWriter.writeRecords([episodeData]);
      return episodeData;
   } catch (error) {
      if (retries < MAX_RETRIES) {
         logMessage(`Retrying ${url} (${retries + 1}/${MAX_RETRIES})`);
         await delay(2000);
         return scrapeEpisodeProfile(url, retries + 1);
      } else {
         logMessage(`Failed to scrape ${url} after ${MAX_RETRIES} retries`);
         return null;
      }
   }
}

(async () => {
   const alreadyScrapedUrls = loadPreviouslyScrapedUrls();
   const episodeUrls = await getAllEpisodeUrls();
   logMessage(`Found ${episodeUrls.length} episode URLs`);

   const results = [];

   for (const url of episodeUrls) {
      if (alreadyScrapedUrls.has(url)) {
         logMessage(`Skipping already scraped URL: ${url}`);
         continue;
      }

      const episodeData = await scrapeEpisodeProfile(url);

      if (episodeData) {
         results.push(episodeData);
         logMessage(`Successfully scraped: ${url}`);
         await csvWriter.writeRecords([episodeData]);
      } else {
         logMessage(`Failed to scrape: ${url}`);
      }
      await delay(100); // Delay to avoid rate limiting
   }

   logMessage('Scraping completed. Total episodes scraped: ' + results.length);
})();
