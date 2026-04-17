from fastapi import FastAPI
from pydantic import BaseModel
from gliner import GLiNER

app = FastAPI()

# Labels map directly to ProviderSearchRequest fields
LABELS = ["state", "city", "zip", "specialty", "provider_type", "name"]

model = GLiNER.from_pretrained("urchade/gliner_medium-v2.1")


class ExtractRequest(BaseModel):
    text: str


class ExtractResponse(BaseModel):
    state: str | None = None
    city: str | None = None
    zip: str | None = None
    specialty: str | None = None
    provider_type: str | None = None
    name: str | None = None


@app.post("/extract", response_model=ExtractResponse)
def extract(req: ExtractRequest):
    entities = model.predict_entities(req.text, LABELS, threshold=0.4)

    result = {}
    for ent in entities:
        label = ent["label"]
        # keep the first match per label
        if label not in result:
            result[label] = ent["text"]

    return ExtractResponse(**result)
