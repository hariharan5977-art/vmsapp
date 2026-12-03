const { execSync } = require('child_process');
const fs = require('fs');

const now = Date.now();
const startTime = now - 30 * 60 * 1000; // 30 mins ago
const endTime = now;

console.log(`Searching logs from ${new Date(startTime).toISOString()} to ${new Date(endTime).toISOString()}`);

try {
    const cmd = `aws logs filter-log-events --log-group-name /vms/fargate --start-time ${startTime} --end-time ${endTime} --region ap-south-1`;
    console.log(`Running command...`);
    const out = execSync(cmd, { env: { ...process.env, PYTHONUTF8: '1', PYTHONIOENCODING: 'utf-8' }, maxBuffer: 50 * 1024 * 1024 });
    fs.writeFileSync('gw_detailed.json', out);
    
    const parsed = JSON.parse(out.toString());
    console.log(`Successfully retrieved ${parsed.events.length} log events.`);
    
    // Print the last 200 events
    parsed.events.slice(-200).forEach(e => {
        console.log(`[${new Date(e.timestamp).toLocaleTimeString()}] [${e.logStreamName}] ${e.message.trim()}`);
    });
} catch (e) {
    console.error('Failed to retrieve logs:', e.message);
}
