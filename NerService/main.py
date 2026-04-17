from fastapi import FastAPI
from pydantic import BaseModel
from gliner import GLiNER
import re

app = FastAPI()

# Updated labels (zip → "zip code")
LABELS = [
    "street_number",
    "street_name",
    "city",
    "state",
    "zip_code",
    "provider_type",
    "range"
]

model = GLiNER.from_pretrained("urchade/gliner_medium-v2.1")


class ExtractRequest(BaseModel):
    text: str


class ExtractResponse(BaseModel):
    street_number: str | None = None
    street_name: str | None = None
    city: str | None = None
    state: str | None = None
    zip_code: str | None = None
    provider_type: str | None = None
    range: float | None = None


def parse_range(text: str) -> float | None:
    match = re.search(r"\d+(\.\d+)?", text)
    return float(match.group()) if match else None


def is_zip(text: str) -> bool:
    return bool(re.fullmatch(r"\d{5}", text))


@app.post("/extract", response_model=ExtractResponse)
def extract(req: ExtractRequest):
    print("\n--- Incoming Request ---")
    print(req.text)

    entities = model.predict_entities(req.text, LABELS, threshold=0.4)

    print("\n--- Raw Entities ---")
    for e in entities:
        print(f"{e['label']}: '{e['text']}' (score={e['score']:.3f})")

    # pick best per label
    best = {}
    for ent in entities:
        label = ent["label"]
        if label not in best or ent["score"] > best[label]["score"]:
            best[label] = ent

    result = {}

    # provider type
    if "provider_type" in best:
        result["provider_type"] = best["provider_type"]["text"]

    # range
    if "range" in best:
        result["range"] = parse_range(best["range"]["text"])

    # zip code (renamed label)
    if "zip_code" in best:
        zip_val = best["zip_code"]["text"]
        if is_zip(zip_val):
            result["zip_code"] = zip_val

    # city/state
    if "city" in best:
        result["city"] = best["city"]["text"]

    if "state" in best:
        result["state"] = best["state"]["text"]

    # street components
    if "street_number" in best:
        result["street_number"] = best["street_number"]["text"]

    if "street_name" in best:
        result["street_name"] = best["street_name"]["text"]

    print("\n--- Final Result ---")
    for k, v in result.items():
        print(f"{k}: {v}")

    return ExtractResponse(**result)