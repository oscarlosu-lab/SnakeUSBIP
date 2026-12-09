FROM debian:bookworm-slim@sha256:e67eeead736ff7bbe258ef088bff683635c561b1fcfefad0806c1df4ab49ce0e

LABEL org.opencontainers.image.title="SnakeUSBIP Server"
LABEL org.opencontainers.image.description="Lightweight Plug & Play USB/IP Server for HomeLab, Unraid, TrueNAS & Proxmox"
LABEL org.opencontainers.image.url="https://github.com/oscarlosu-lab/SnakeUSBIP"
LABEL org.opencontainers.image.licenses="GPL-3.0"

RUN apt-get update && \
    apt-get install -y --no-install-recommends usbip hwdata usbutils kmod ca-certificates && \
    rm -rf /var/lib/apt/lists/*

COPY scripts/install-server.sh /usr/local/bin/install-server.sh
COPY docker/entrypoint.sh /usr/local/bin/entrypoint.sh

RUN chmod +x /usr/local/bin/install-server.sh /usr/local/bin/entrypoint.sh

EXPOSE 3240/tcp

ENTRYPOINT ["/usr/local/bin/entrypoint.sh"]
