# Alibite: spec, second draft

## The idea

1. **Log**: every meal, what was in it, and every symptom.
2. **Suspect**: the app compares meals with and without each ingredient and lists possible triggers.
3. **Test**: the app helps me test one suspect at a time, same dish with and without it.
4. **Verdict**: the result becomes my own tolerance list, with the amount I can handle.

A log can only show what tends to go together. The test in step 3 is what gives a more reliable answer.

## Data

`?` means the field may be empty.

- `Food`: name, total grams?, ingredients complete, archived, counts as food?
- `FoodIngredient`: food, ingredient (another food), position, grams?, amount text?
- `Meal`: eaten at, size? (small, normal, large), place?, note?
- `MealItem`: meal, food, grams?, amount text?
- `Symptom`: started at, ended at?, severity 1-10, type, note?
- `Day`: date, usable, stress?, sleep hours?, note?

Built later, together with the feature that needs them:

- `Experiment`: food or group, dish (a food), planned meals, status, outcome
- `Tolerance`: food or group, verdict (ok, unsure, avoid), tolerated amount, reason, allergy yes/no

### Food

- A food is anything I can eat: garlic, a brand of cheese or a whole lasagne. There is no separate type for dishes or recipes.
- Ingredients are other foods. Position is the order on the label.
- Total grams is the weight of the finished dish.
- Ingredients complete means that nothing else is in the food. It is false by default, and the form asks when a food is created, so that plain foods such as rice get marked as complete.
- Counts as links a variant to a general food. Silver onion keeps its own score and also counts in the score for onion. Ingredients are not inherited through this link, or lactose-free milk would get lactose from milk.
- Editing a food has two choices: "Fix a mistake" changes old meals too, "Recipe changed" saves a new food.
- Foods are archived, not deleted. Warn when I log a dish that contains an archived food.

### Meal

- Eaten at is the time of the first bite, not the time of logging. Otherwise a fast reaction seems to come before the meal.
- A meal has no reaction. A symptom can come from an earlier meal, so a reaction on one meal can blame the wrong food.
- Alcohol and medication are logged as foods in a meal.

### Symptom

- One symptom per episode, with the time it started. If it gets worse, raise the severity instead of adding a new one, or the next meal gets the blame.
- Empty ended at means that it is still going on. Ask in the evening if it has stopped, and show it at the top of the page until it has ended. A forgotten one would leave out every later meal.
- Ended at cannot be earlier than started at.

### Day

- Usable means that everything was logged and that nothing else, such as a stomach bug, explains the day. Otherwise "I was fine" and "I forgot to log" look the same.
- A day can be usable even if a symptom was going on during it.

### Rules for stored data

- Empty grams means "not known", never 0. Amount text is free text, such as "2 cloves".
- Times are saved in UTC. Europe/Stockholm decides which day a meal belongs to.
- A food that is used in a recipe or a meal cannot be deleted (`DeleteBehavior.Restrict`).
- A food must not contain itself, directly or through another food. The same goes for counts as.
- Enums are saved as text, not numbers.

## Logging

- A repeated meal takes one tap, a new one under a minute on the phone.
- A day without symptoms is as useful as a bad one, as long as it is marked as usable.
- Symptoms have their own time, since they can come hours after the meal.
- No calories.

## Analysis

- The score is never stored. It is calculated from the log, so it follows when I correct something.
- A meal eaten after a symptom started and before it ended is left out, whatever the severity, because I can't tell if it went well or badly.
- Any other meal went badly if a symptom of severity 5 or more started within 24 hours after the first bite, the same minute included. If not, it went well.
- The severity is a setting. So are the hours, from 1 to 72, so that I can switch to 3 for fast reactions.
- Compare shares, not counts: how often it went badly with the ingredient, and how often without it. Ingredients inside other foods count too.
- A meal only counts if its own day and the next day are usable.
- A meal with an incomplete food never counts as "without" an ingredient. "I don't know" is not the same as "not in it".
- Show nothing until there are at least five meals with and five without. Both numbers are guesses to adjust.
- Show the counts next to each score, such as "bad 6 of 8 with, 5 of 40 without", and the usual time from first bite to symptom.
- Show portion size separately, since a big meal can cause symptoms by itself.
- When two ingredients are always eaten together, say that they cannot be told apart and suggest a test.
- With many ingredients, some will look bad by chance.

## Experiments

- One change at a time: the same dish with and without the suspect, in a similar portion.
- Repeat it, three times each as a starting guess, and only start when the stomach is calm.
- Never suggest testing a food marked as an allergy or one that caused a severe reaction.

## Wording

- Say "often gentle", "unsure" or "possible trigger". Never "safe" or "cause".
- My own log weighs more than general lists.
- The app does not diagnose and gives no advice about medication.
- Suggest talking to a dietitian before cutting out many foods.

## Left out for now

Keep these easy to add:

- Nutrition per 100 g on a food. Then show fat separately, since it can also cause symptoms.
- FODMAP levels, in their own table with a level per amount in grams, because the level depends on the portion. Every level needs a source, otherwise it is unknown.
- Analysis per FODMAP group. Onion, garlic and wheat all contain fructans, so a group shows a pattern sooner.
- An owner on the data. When there is a second user, add `OwnerId` to `Food` (empty means shared) and `UserId` to the rest.

## Data sources

- Livsmedelsverket's open API, CC BY 4.0, credit the source: https://dataportal.livsmedelsverket.se/livsmedel/swagger/index.html. It returns English names with `sprak=2`.
- Open Food Facts for packaged food and barcodes
- FODMAP levels are entered by hand with a source. Do not copy the Monash app's database.

## Build order

1. API and database in Docker Compose: save and fetch foods, meals, symptoms and days
2. Phone-friendly page for logging, with one tap to repeat a meal. Start using the app here.
3. Import foods, paste a recipe
4. Analysis: possible triggers, when there are about 30 usable days
5. Experiments and tolerance list
6. Sign-in with OAuth2/OIDC

## Open questions

- The REST API: addresses, methods, responses and error codes. I design it myself and discuss it with Claude.
- A window longer than 24 hours can reach past the next day. Should more days have to be usable then?
