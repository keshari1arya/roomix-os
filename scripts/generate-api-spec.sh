#!/bin/bash
# Generate OpenAPI specification from RoomixOS API project
# This script must be run from the solution root directory

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Get the script directory and ensure we're in solution root
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
SOLUTION_ROOT="$( cd "$SCRIPT_DIR/.." && pwd )"
cd "$SOLUTION_ROOT"

echo -e "${GREEN}📦 Generating OpenAPI specification for RoomixOS...${NC}"
echo "Working directory: $SOLUTION_ROOT"

# Define paths
API_PROJECT="src/RoomixOS.Api/RoomixOS.Api.csproj"
OUTPUT_DIR="src/RoomixOS.Web/src/assets/api-specs"
OUTPUT_FILE="$OUTPUT_DIR/openapi.json"

# Verify API project exists
if [[ ! -f "$API_PROJECT" ]]; then
    echo -e "${RED}❌ Error: API project not found at $API_PROJECT${NC}" >&2
    echo "Please ensure you're running this script from the solution root directory."
    exit 1
fi

# Create output directory if it doesn't exist
if [[ ! -d "$OUTPUT_DIR" ]]; then
    echo -e "${YELLOW}📁 Creating output directory: $OUTPUT_DIR${NC}"
    mkdir -p "$OUTPUT_DIR"
fi

# Get absolute path for output
ABSOLUTE_OUTPUT="$(cd "$(dirname "$OUTPUT_FILE")" && pwd)/$(basename "$OUTPUT_FILE")"

echo -e "${GREEN}🔨 Building API project...${NC}"
dotnet build "$API_PROJECT" -c Release --no-incremental

if [[ $? -ne 0 ]]; then
    echo -e "${RED}❌ Error: API project build failed${NC}"
    exit 1
fi

echo -e "${GREEN}🚀 Generating OpenAPI specification...${NC}"
# Fix: Use Release configuration to match the build configuration
dotnet run --project "$API_PROJECT" -c Release --no-build -- generate-openapi "$ABSOLUTE_OUTPUT"

if [[ $? -ne 0 ]]; then
    echo -e "${RED}❌ Error: OpenAPI specification generation failed${NC}"
    exit 1
fi

# Verify the file was created
if [[ ! -f "$OUTPUT_FILE" ]]; then
    echo -e "${RED}❌ Error: OpenAPI specification file was not created at $OUTPUT_FILE${NC}"
    exit 1
fi

# Validate JSON (basic check)
if ! jq empty "$OUTPUT_FILE" 2>/dev/null; then
    echo -e "${YELLOW}⚠️  Warning: Generated file may not be valid JSON (jq not available to verify)${NC}"
else
    # Get some stats about the generated spec
    TITLE=$(jq -r '.info.title // "Unknown"' "$OUTPUT_FILE")
    VERSION=$(jq -r '.info.version // "Unknown"' "$OUTPUT_FILE")
    PATHS_COUNT=$(jq '.paths | length' "$OUTPUT_FILE")
    SCHEMAS_COUNT=$(jq '.components.schemas | length // 0' "$OUTPUT_FILE")
    
    echo -e "${GREEN}✅ OpenAPI specification generated successfully!${NC}"
    echo ""
    echo "   File: $OUTPUT_FILE"
    echo "   Title: $TITLE"
    echo "   Version: $VERSION"
    echo "   Paths: $PATHS_COUNT"
    echo "   Schemas: $SCHEMAS_COUNT"
    echo ""
    echo -e "${GREEN}✨ Ready for frontend API client generation${NC}"
fi

exit 0


