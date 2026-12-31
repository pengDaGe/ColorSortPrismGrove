#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p Builds/AdSDK
install_sdk() {
    local name="$1" resource="$2" checksum="$3" archive="Builds/AdSDK/$1.zip"
    if ! echo "$checksum  $archive" | shasum -a 256 -c - >/dev/null 2>&1; then
        curl --proto '=https' --proto-redir '=https' -fLsS --retry 2 --max-time 240 "https://dl.google.com/googleadmobadssdk/$resource" -o "$archive"
    fi
    echo "$checksum  $archive" | shasum -a 256 -c -
    unzip -oq "$archive" -d Builds/AdSDK
}
install_sdk GoogleMobileAds 9721b8258709181c/googlemobileadsios-spm-13.13.0.zip 9721b8258709181c07ccb886f1acb60d2675e56992f70ef0780161ef2cee555b
install_sdk UserMessagingPlatform 90fe6bf3b0f4ce0d/googleusermessagingplatformios-spm-3.1.0.zip 90fe6bf3b0f4ce0d0199628c0871de58b6f673375148b98d52348aecc86db231
