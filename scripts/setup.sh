#!/bin/bash
# HolBill Development Setup Script
# This script sets up the development environment

set -e

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Print colored message
print_status() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Check prerequisites
check_prerequisites() {
    print_status "Checking prerequisites..."
    
    # Check .NET SDK
    if command -v dotnet &> /dev/null; then
        DOTNET_VERSION=$(dotnet --version)
        print_success ".NET SDK found: $DOTNET_VERSION"
    else
        print_error ".NET SDK not found. Please install .NET 8 SDK from https://dotnet.microsoft.com/download"
        exit 1
    fi
    
    # Check Docker (optional)
    if command -v docker &> /dev/null; then
        DOCKER_VERSION=$(docker --version)
        print_success "Docker found: $DOCKER_VERSION"
    else
        print_warning "Docker not found. You can run PostgreSQL manually or install Docker."
    fi
    
    # Check PostgreSQL client (optional)
    if command -v psql &> /dev/null; then
        PSQL_VERSION=$(psql --version)
        print_success "PostgreSQL client found: $PSQL_VERSION"
    else
        print_warning "PostgreSQL client not found. Install postgresql-client for database commands."
    fi
}

# Setup environment file
setup_env() {
    print_status "Setting up environment file..."
    
    if [ ! -f .env ]; then
        cp .env.example .env
        print_success "Created .env file from .env.example"
        print_warning "Please edit .env file with your configuration before proceeding"
    else
        print_warning ".env file already exists, skipping..."
    fi
}

# Restore NuGet packages
restore_packages() {
    print_status "Restoring NuGet packages..."
    dotnet restore
    print_success "Packages restored successfully"
}

# Build solution
build_solution() {
    print_status "Building solution..."
    dotnet build --configuration Debug --no-restore
    print_success "Solution built successfully"
}

# Run database migrations
run_migrations() {
    print_status "Running database migrations..."
    
    # Check if EF tools are installed
    if ! dotnet ef --version &> /dev/null; then
        print_status "Installing Entity Framework Core tools..."
        dotnet tool install --global dotnet-ef
    fi
    
    # Run migrations
    cd src/HolBill.Infrastructure
    dotnet ef database update --startup-project ../HolBill.Api
    cd ../..
    
    print_success "Database migrations completed"
}

# Run tests
run_tests() {
    print_status "Running tests..."
    dotnet test --no-build --verbosity normal
    print_success "All tests passed"
}

# Start development servers
start_dev() {
    print_status "Starting development server..."
    cd src/HolBill.Api
    dotnet run --launch-profile "Development"
}

# Docker development setup
docker_setup() {
    print_status "Starting Docker containers..."
    
    if ! command -v docker &> /dev/null; then
        print_error "Docker is not installed"
        exit 1
    fi
    
    # Start PostgreSQL and pgAdmin
    docker-compose --profile dev up -d postgres pgadmin
    
    print_success "Docker containers started"
    print_status "PostgreSQL: localhost:5432"
    print_status "pgAdmin: http://localhost:5050"
}

# Docker full stack
docker_full() {
    print_status "Starting full Docker stack..."
    
    docker-compose --profile dev up -d
    
    print_success "Full stack started"
    print_status "API: http://localhost:5000"
    print_status "Swagger: http://localhost:5000/swagger"
}

# Print usage
usage() {
    echo "HolBill Development Setup Script"
    echo ""
    echo "Usage: $0 [command]"
    echo ""
    echo "Commands:"
    echo "  check       Check prerequisites"
    echo "  setup       Full local setup (restore, build, migrate)"
    echo "  restore     Restore NuGet packages"
    echo "  build       Build the solution"
    echo "  migrate     Run database migrations"
    echo "  test        Run all tests"
    echo "  start       Start the API server"
    echo "  docker-db   Start PostgreSQL in Docker"
    echo "  docker-all  Start full stack in Docker"
    echo ""
}

# Main script
case "${1:-setup}" in
    check)
        check_prerequisites
        ;;
    setup)
        check_prerequisites
        setup_env
        restore_packages
        build_solution
        echo ""
        print_success "Setup completed!"
        print_status "Next steps:"
        echo "  1. Configure your .env file"
        echo "  2. Start PostgreSQL: ./scripts/setup.sh docker-db"
        echo "  3. Run migrations: ./scripts/setup.sh migrate"
        echo "  4. Run tests: ./scripts/setup.sh test"
        echo "  5. Start server: ./scripts/setup.sh start"
        ;;
    restore)
        restore_packages
        ;;
    build)
        build_solution
        ;;
    migrate)
        run_migrations
        ;;
    test)
        run_tests
        ;;
    start)
        start_dev
        ;;
    docker-db)
        docker_setup
        ;;
    docker-all)
        docker_full
        ;;
    *)
        usage
        exit 1
        ;;
esac
