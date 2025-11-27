module Analyzer

open System


let calculateAverage (wordCount: int) (sentenceCount: int) =
    if sentenceCount = 0 then 
        0.0
    else 
        float wordCount / float sentenceCount


let getTopWords (words: string array) =
    words
    |> Array.map (fun w -> w.ToLower()) 
    |> Array.countBy id 
    |> Array.sortByDescending snd 
    |> Array.truncate 10 


let calculateAverageWordLength (words: string array) =
    if words.Length = 0 then 
        0.0
    else
       
        let totalCharacters = words |> Array.sumBy (fun w -> w.Length)
        float totalCharacters / float words.Length


let estimateDifficulty (avgSentenceLen: float) (avgWordLen: float) =
   
    if avgSentenceLen > 15.0 || avgWordLen > 5.0 then "Hard"

    elif avgSentenceLen > 10.0 then "Medium"

    else "Easy"