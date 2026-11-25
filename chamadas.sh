#!/bin/sh
# usage: chamadas.sh <port>
B=http://localhost:$1
echo '$ curl -X POST /tasks  {"title":"Write the script"}'
curl -s -i -X POST $B/tasks -H 'Content-Type: application/json' -d '{"title":"Write the script"}' | grep -E '^(HTTP|\{)' | tr -d '\r'
echo '$ curl -X POST /tasks  {"title":""}'
curl -s -i -X POST $B/tasks -H 'Content-Type: application/json' -d '{"title":""}' | grep -E '^(HTTP|\{)' | tr -d '\r'
echo '$ curl -X PUT /tasks/1/done'
curl -s -i -X PUT $B/tasks/1/done | grep -E '^(HTTP|\{)' | tr -d '\r'
echo '$ curl -X PUT /tasks/99/done'
curl -s -i -X PUT $B/tasks/99/done | grep -E '^HTTP' | tr -d '\r'
echo '$ curl /tasks'
curl -s $B/tasks; echo
