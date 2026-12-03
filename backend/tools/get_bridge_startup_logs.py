import boto3
import datetime

client = boto3.client('logs', region_name='ap-south-1')

log_group = '/vms/fargate'
log_stream = 'bridge/tvt-bridge/27afe696b2324e31a7eda98332e880b1'

# Get all events from this stream
response = client.get_log_events(
    logGroupName=log_group,
    logStreamName=log_stream,
    startFromHead=True,
    limit=200
)

events = response.get('events', [])
print(f"Total events: {len(events)}")
print("=" * 80)
for e in events:
    ts = datetime.datetime.fromtimestamp(e['timestamp']/1000, tz=datetime.timezone.utc)
    msg = e['message'].rstrip('\r\n')
    print(f"[{ts.strftime('%H:%M:%S')}] {msg}")
