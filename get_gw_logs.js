const { execSync } = require('child_process');
const fs = require('fs');

// We want to look around 15:10:00 to 15:20:00 local time (which matches the client's clock of 15:13:39)
// Let's search from 30 minutes ago to 10 minutes ago
const now = Date.now();
const startTime = now - 45 * 60 * 1000; // 45 mins ago
const endTime = now - 15 * 60 * 1000;   // 15 mins ago

console.log(`Searching logs from ${new Date(startTime).toISOString()} to ${new Date(endTime).toISOString()}`);

try {
    const cmd = `aws logs filter-log-events --log-group-name /vms/fargate --start-time ${startTime} --end-time ${endTime} --filter-pattern "session" --region ap-south-1`;
    console.log(`Running: ${cmd}`);
    const out = execSync(cmd, { env: { ...process.env, PYTHONUTF8: '1', PYTHONIOENCODING: 'utf-8' }, maxBuffer: 10 * 1024 * 1024 });
    fs.writeFileSync('gateway_sessions_filtered.json', out);
    
    const parsed = JSON.parse(out.toString());
    console.log(`Successfully retrieved ${parsed.events.length} log events.`);
    
    // Print a quick summary of session messages
    parsed.events.forEach(e => {
        console.log(`[${new Date(e.timestamp).toLocaleTimeString()}] ${e.message.trim()}`);
    });
} catch (e) {
    console.error('Failed to retrieve logs:', e.message);
}
