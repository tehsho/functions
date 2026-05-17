# Product Import Sample

Simple Azure Function prototype for importing product data from a ZIP file into CosmosDB.

## Goals

This sample demonstrates:

- Clean separation of concerns
- Simple Azure Function design
- Dependency Injection
- Basic CosmosDB integration
- Readable prototype architecture

## Structure

```text
Functions/
Services/
Models/
```

## Flow

```text
HTTP Request
    ↓
Azure Function
    ↓
Import Processor
    ↓
CosmosDB
```

## Endpoint

```http
POST /products/{opco}/import
```

## Request

- multipart/form-data
- upload a `.zip` file

## Notes

This is intentionally simplified for:
- interview exercises
- prototypes
- learning purposes

Not production-ready.