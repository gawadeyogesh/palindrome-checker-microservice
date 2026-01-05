#!/usr/bin/env bash
# usage: ./nats/health.sh
nats request health.palindrome.service hello | jq

