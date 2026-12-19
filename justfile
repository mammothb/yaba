# https://just.systems

APP_PROJECT := "$(pwd)/src/Yaba.Desktop/Yaba.Desktop.csproj"
COVERAGE_DIR := "$(pwd)/coverage"
COVERAGE_FILE := "coverage.cobertura.xml"
COVERAGE_XML := f"{{ COVERAGE_DIR }}/{{ COVERAGE_FILE }}"
PUBLISH_DIR := "$(pwd)/publish"
RID := "win-x64"

build:
    dotnet build --runtime {{ RID }} --configuration Debug

clean:
    rm -rf {{ COVERAGE_DIR }} {{ PUBLISH_DIR }}
    find . -type d \( -name bin -o -name obj \) -exec rm -rf {} + 2>/dev/null || true
    dotnet clean

coverage:
    mkdir -p {{ COVERAGE_DIR }}
    dotnet test \
        --runtime {{ RID }} \
        --configuration Debug \
        --coverage \
        --coverage-output-format cobertura \
        --coverage-output {{ COVERAGE_FILE }} \
        --results-directory {{ COVERAGE_DIR }}

coverage-report: coverage
    dotnet reportgenerator \
        -reports:{{ COVERAGE_XML }} \
        -targetdir:{{ COVERAGE_DIR }}/html \
        -reporttypes:Html
    dotnet reportgenerator \
        -reports:{{ COVERAGE_XML }} \
        -targetdir:{{ COVERAGE_DIR }} \
        -reporttypes:TextSummary
    @echo "Report: {{ COVERAGE_DIR }}/html/index.html"

publish:
    dotnet publish {{ APP_PROJECT }} \
        --runtime {{ RID }} \
        --configuration Release \
        --output {{ PUBLISH_DIR }}

restore:
    dotnet restore --runtime {{ RID }}

run:
    dotnet run --project {{ APP_PROJECT }} --runtime {{ RID }} --configuration Debug

test:
    dotnet test --configuration Debug

