UPDATE ServiceRequests
SET TrackingNumber = 'TS-OLD-' + CAST(Id AS VARCHAR(20))
WHERE TrackingNumber IS NULL;