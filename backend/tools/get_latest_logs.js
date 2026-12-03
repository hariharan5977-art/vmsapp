const { execSync } = require('child_process');
const fs = require('fs');

const now = Date.now();
const startTime = now - 30 * 60 * 1000; // 30 mins ago (accounts for host clock offset)
const endTime = now;

console.log(`Searching logs from ${new Date(startTime).toISOString()} to ${new Date(endTime).toISOString()}`);

try {
    const cmd = `aws logs filter-log-events --log-group-name /vms/fargate --start-time ${startTime} --end-time ${endTime} --region ap-south-1 > gw_now.json`;
    console.log(`Running command...`);
    execSync(cmd, { env: { ...process.env, PYTHONUTF8: '1', PYTHONIOENCODING: 'utf-8' }, stdio: 'inherit' });
    
    const rawData = fs.readFileSync('gw_now.json', 'utf8');
    const parsed = JSON.parse(rawData);
    console.log(`Successfully retrieved ${parsed.events.length} log events.`);
    
    // Output the last 50 events to console
    const lastEvents = parsed.events.slice(-50);
    lastEvents.forEach(e => {
        console.log(`[${new Date(e.timestamp).toLocaleTimeString()}] [${e.logStreamName}] ${e.message.trim()}`);
    });
} catch (e) {
    console.error('Failed to retrieve logs:', e.message);
}
