# Build stage
FROM node:20-alpine AS build-env
ARG SKIP_API_GENERATION=false
WORKDIR /app

# Copy package files
COPY package.json yarn.lock ./

# Install dependencies
RUN yarn install --frozen-lockfile

# Copy source code
COPY . .

# Verify OpenAPI spec exists before generating API client
RUN if [ ! -f "src/assets/api-specs/openapi.json" ]; then \
      echo "❌ Error: OpenAPI specification file not found at src/assets/api-specs/openapi.json"; \
      echo "Please run 'scripts/generate-api-spec.sh' before building the Docker image."; \
      echo "Or ensure the OpenAPI spec is included in the build context."; \
      exit 1; \
    fi && \
    echo "✅ OpenAPI spec found, generating API client..."

# Generate Angular API client from existing OpenAPI spec (can be skipped via build arg)
RUN if [ "$SKIP_API_GENERATION" = "true" ]; then \
      echo "⚠️  Skipping API client generation as requested"; \
    else \
      yarn generate:api:file; \
    fi

# Build the Angular application for production
RUN yarn build --configuration production

# Runtime stage with Nginx
FROM nginx:alpine AS final

# Install curl for health checks
RUN apk add --no-cache curl

# Copy built application to nginx
COPY --from=build-env /app/dist/Spike/browser /usr/share/nginx/html

# Copy nginx configuration (replace default nginx.conf)
COPY nginx.conf /etc/nginx/nginx.conf
RUN rm -f /etc/nginx/conf.d/default.conf

# Copy runtime configuration script
COPY docker/update-config.sh /usr/local/bin/update-config.sh
RUN chmod +x /usr/local/bin/update-config.sh

# Create non-root user
RUN addgroup -g 1001 -S appgroup && \
    adduser -S appuser -u 1001 -G appgroup

# Set permissions
RUN chown -R appuser:appgroup /usr/share/nginx/html && \
    chown -R appuser:appgroup /var/cache/nginx && \
    chown -R appuser:appgroup /var/log/nginx && \
    chown -R appuser:appgroup /etc/nginx/conf.d
    
# Make nginx directories writable
RUN touch /var/run/nginx.pid && \
    chown -R appuser:appgroup /var/run/nginx.pid

USER appuser

EXPOSE 80

# Health check
HEALTHCHECK --interval=30s --timeout=10s --retries=3 --start-period=30s \
    CMD curl -f http://localhost/health || exit 1

# Start nginx with configuration update
CMD ["/usr/local/bin/update-config.sh"]
