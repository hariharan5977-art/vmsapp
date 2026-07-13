const { execSync } = require('child_process');
const fs = require('fs');

// Get startup logs from the moment the current task started
const taskStartTime = 1782389396000;
const endTime = Date.now();

const streamName = 'bridge/tvt-bridge/f53871902c5b4bd498c1236340df6639';

console.log(`Fetching startup logs from ${new Date(taskStartTime).toISOString()}...`);

try {
    const cmd = `aws logs get-log-events --log-group-name /vms/fargate --log-stream-name "${streamName}" --start-time ${taskStartTime} --end-time ${endTime} --start-from-head --limit 200 --region ap-south-1 > bridge_startup_raw.json`;
    execSync(cmd, { env: { ...process.env, PYTHONUTF8: '1', PYTHONIOENCODING: 'utf-8' }, stdio: 'inherit' });
    
    const rawData = fs.readFileSync('bridge_startup_raw.json', 'utf8');
    const parsed = JSON.parse(rawData);
    const events = parsed.events || [];
    console.log(`\nTotal startup events: ${events.length}`);
    console.log("=".repeat(80));
    events.forEach(e => {
        const ts = new Date(e.timestamp).toISOString().substr(11, 8);
        const msg = (e.message || '').replace(/[\r\n]+$/, '');
        console.log(`[${ts}] ${msg}`);
    });
} catch (e) {
    console.error('Failed:', e.message);
}
