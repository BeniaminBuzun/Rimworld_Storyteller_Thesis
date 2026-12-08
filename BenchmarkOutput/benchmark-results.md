## Detailed Results

| Model | Run | Cued | Returned | Full Event | Passed Validation | LetterTitle | LetterText | Effects | Run (ms) | Error |
|---|---:|---:|---:|---|---|---|---|---|---:|---|
| gemma4:12b | 1 | 2 | 2 | YES | - | The Hunger's Tithe | Oliver dreamt of a banquet where the floor was made of rice and silk. He woke to find his hands clutching a heavy sack while the others wept for their missing grain. The pantry groaned under the weight of an invisible theft. Reality simply moved some things from one pocket to another. | LoseItems, PawnFoundItems | 11361 |  |
| granite4.2:3b | 1 | 2 | 2 | YES | - | Alpaca Shift | Pepper found a medicine kit wrapped in moss. The market fell silent as the colony watched, waiting for the ritual to unfold. Oliver slept beneath his blanket, unaware of the weight shifting among them. Griff stared at the rain, not knowing why it felt like fate had turned its back. | LoseItems, PawnFoundItems | 3169 |  |
| granite4.2:8b | 1 | 2 | 2 | YES | - | Log Promise Rain | Oliver placed his cracked knuckle against the bark of the sleeping log pile like a promise. The log split without sound, and three logs rolled away into the rain-softened soil. Griff muttered that trees remember promises they don’t keep. That night Pepper dreamed of rice growing up through cracks. | LoseItems, PawnFoundItems | 8362 |  |
| lfm2.5:8b | 1 | 2 | 2 | YES | - | Morning Brew | Morning brew was bitter. Cargo hold empty now. Smallholder found rusted can. Grain shipments delayed again. | LoseItems, PawnFoundItems | 2149 |  |
| phi4:14b | 1 | 2 | 2 | YES | - | Rainforest Rendezvous | In the cool, drenching rain, Oliver's gun slipped from his grasp unnoticed amid rustling leaves. Griff, emerging in pursuit of quietude, found a revolver gleaming on the ground behind his bedroom. As Pepper savored her meal, an industrious egg materialized near where they sat, as if conjured by unseen hands. A pact with the rain itself seemed etched invisibly upon their lives. | LoseItems, PawnFoundItems | 13889 |  |
| qwen3.5:0.8b | 1 | 2 | 0 | NO | - |  |  |  | 2907 | letterTitle is blank. |
| qwen3.5:9b | 1 | 2 | 2 | YES | - | Empty Hands | Oliver tossed his bruised hand into the mud and cursed the sky for taking more than it gave. The floorboards drank Oliver’s sorrow until a wooden log floated back to rest on Griff's lap with no effort at all. | LoseItems, PawnFoundItems | 8797 |  |
| SpeakLeash/bielik-11b-v3.1-instruct:Q4_K_M | 1 | 2 | 2 | YES | - | Rainbow's Curse | The morning fog swirled around the kitchen table like a sick dream. Oliver, who always loved sunrise prayers, instead whispered to the mist to take his hunger away instead. By noon, the colony found their stockpiles missing just enough food to last until harvest. Pepper, who had kept vigil under the rainforest moonlight, discovered instead a small heap of unusable emu eggs left beside her water skin. | LoseItems, PawnFoundItems | 13151 |  |

## Summary by Model

| Model | Total | Full Event | Full Event % | Passed Validation (effects dropped) | Failed | Avg Latency (ms) |
|---|---:|---:|---:|---:|---:|---:|
| gemma4:12b | 1 | 1 | 100.0% | 0 | 0 | 11361 |
| granite4.2:3b | 1 | 1 | 100.0% | 0 | 0 | 3169 |
| granite4.2:8b | 1 | 1 | 100.0% | 0 | 0 | 8362 |
| lfm2.5:8b | 1 | 1 | 100.0% | 0 | 0 | 2149 |
| phi4:14b | 1 | 1 | 100.0% | 0 | 0 | 13889 |
| qwen3.5:0.8b | 1 | 0 | 0.0% | 0 | 1 | 0 |
| qwen3.5:9b | 1 | 1 | 100.0% | 0 | 0 | 8797 |
| SpeakLeash/bielik-11b-v3.1-instruct:Q4_K_M | 1 | 1 | 100.0% | 0 | 0 | 13151 |

## Summary Overall

| Scope | Total | Full Event | Full Event % | Passed Validation (effects dropped) | Failed | Avg Latency (ms) |
|---|---:|---:|---:|---:|---:|---:|
| All | 8 | 7 | 87.5% | 0 | 1 | 8696 |

