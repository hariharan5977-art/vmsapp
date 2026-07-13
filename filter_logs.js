const fs = require('fs');

const raw = fs.readFileSync('gw_now.json', 'utf8');
const data = JSON.parse(raw);
console.log("First event:", data.events[0]);

const startTime = new Date(data.events[0].timestamp).toISOString();
const endTime = new Date(data.events[data.events.length - 1].timestamp).toISOString();
console.log(`Log Range: ${startTime} to ${endTime}`);

const messages = data.events.map(e => `[${new Date(e.timestamp).toLocaleTimeString()}] [${e.logStreamName}] ${e.message.trim()}`);
fs.writeFileSync('all_messages.txt', messages.join('\n'), 'utf8');
console.log("Wrote all messages to all_messages.txt");

