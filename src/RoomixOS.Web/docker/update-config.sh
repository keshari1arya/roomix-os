#!/bin/sh

# Update Angular runtime configuration with environment variables
# This allows the frontend to be configured at deployment time without rebuilding

CONFIG_FILE="/usr/share/nginx/html/assets/config/app-config.json"

echo "Updating runtime configuration..."

# Replace placeholders with environment variables
sed -i "s|API_BASE_URL_PLACEHOLDER|${API_BASE_URL:-http://localhost:5000}|g" "$CONFIG_FILE"
sed -i "s|GUEST_APP_URL_PLACEHOLDER|${GUEST_APP_URL:-http://localhost:4200}|g" "$CONFIG_FILE"

echo "Configuration updated successfully:"
cat "$CONFIG_FILE"

# Start nginx
exec nginx -g "daemon off;"