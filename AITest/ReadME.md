## 1. Relevance
- **Checks:** does the answer corresponds to the question?
- **Use cases:** FAQ assistants, search assistants.
- **.NET:** `RelevanceEvaluator`
 
## 2. Coherence and fluency
- **Checks:** is the answer logical, readable and grammatically natural?
- **Use cases:** any text generation, such as emails or summaries.
- **.NET:** `CoherenceEvaluator`, `FluencyEvaluator`
 
## 3. Groundedness (faithfulness)
- **Checks:** is the answer based only on the context you gave, without hallucinations ?
- **Use cases:** RAG apps, chat with your documents, company knowledge bots.
- **.NET:** `GroundednessEvaluator`
 
## 4. Retrieval quality
- **Checks:** did the semantic search find correct chunks ?
- **Use cases:** RAG apps.
- **.NET:** `RetrievalEvaluator`
 
## 5. Completeness
- **Checks:** does the answer include everything it should?
- **Use cases:** can be any.
- **.NET:** `CompletenessEvaluator`
 
## 6. NLP
- **Checks:** does the answer match a known correct answer?
- **Use cases:** Q&A with fixed answers, classification, data extraction, translation.
- **.NET:**
  - `F1Evaluator`, `BLEUEvaluator`, `GLEUEvaluator` (no AI judge, cheap)
 
## 7. Tool call accuracy
- **Checks:** did the AI pick the right tool and pass the right arguments?
- **Use cases:** agents that take actions.
- **.NET:** `ToolCallAccuracyEvaluator`
 
## 8. Safety
- **Checks:** harmful content (violence, hate, sexual content, self-harm) and copyrighted material.
- **Use cases:** any public-facing chatbot, apps for children, regulated industries.
- **.NET:** `ContentHarmEvaluator`, `ProtectedMaterialEvaluator` (needs Azure Foundry)
 
## Ways to reduce eval cost
1. Use response caching from the Reporting library.
2. Use a cheaper judge model for simple metrics like Fluency and Coherence.
3. Use NLP evaluators when you have a fixed expected answer. 