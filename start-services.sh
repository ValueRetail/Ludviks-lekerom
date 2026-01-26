#!/bin/bash

echo "Starting MCP Ecosystem Services..."

# Function to check if a service is running on a port
check_service() {
    local port=$1
    local name=$2
    if nc -z localhost $port 2>/dev/null; then
        echo "✓ $name is running on port $port"
        return 0
    else
        echo "✗ $name not responding on port $port"
        return 1
    fi
}

# Start ExternalApiHub
echo "Starting ExternalApiHub..."
cd /home/ludvik/dev/ExternalApiHub
dotnet run &
EXTERNAL_PID=$!
sleep 3

if check_service 5105 "ExternalApiHub"; then
    echo "ExternalApiHub started successfully"
else
    echo "ExternalApiHub failed to start"
    exit 1
fi

# Start ExternalApiMcpHttp
echo "Starting ExternalApiMcpHttp..."
cd /home/ludvik/dev/ExternalApiMcpHttp
dotnet run &
HTTP_PID=$!
sleep 3

if check_service 5005 "ExternalApiMcpHttp"; then
    echo "ExternalApiMcpHttp started successfully"
else
    echo "ExternalApiMcpHttp failed to start"
    exit 1
fi

# Start Next.js
echo "Starting Next.js..."
cd /home/ludvik/dev/external-api-web
npm run dev &
NEXT_PID=$!
sleep 5

if check_service 3000 "Next.js"; then
    echo "Next.js started successfully"
    echo ""
    echo "All services running:"
    echo "- ExternalApiHub: http://localhost:5105"
    echo "- ExternalApiMcpHttp: http://localhost:5005"
    echo "- Next.js Chat: http://localhost:3000/chat"
    echo ""
    echo "Press Ctrl+C to stop all services"
    trap "echo 'Stopping services...'; kill $EXTERNAL_PID $HTTP_PID $NEXT_PID 2>/dev/null; exit" INT
    wait
else
    echo "Next.js failed to start"
    kill $EXTERNAL_PID $HTTP_PID 2>/dev/null
    exit 1
fi