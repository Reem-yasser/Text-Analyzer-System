module FileHandler

open System.IO
open System.Text.Json

type WordStat = {
    Word: string
    Frequency: int
}


type Report = {
    TotalWords: int
    TotalSentences: int
    TotalParagraphs: int        
    AverageSentenceLength: float
    AverageWordLength: float   
    DifficultyLevel: string    
    TopWords: WordStat list
}

let readTextFile (path: string) =
    if File.Exists(path) then
        try File.ReadAllText(path) with | _ -> ""
    else ""

let saveReportToJSON (report: Report) (path: string) =
    try
        let options = JsonSerializerOptions(WriteIndented = true)
        let jsonString = JsonSerializer.Serialize(report, options)
        File.WriteAllText(path, jsonString)
    with
    | ex -> printfn "Error saving report: %s" ex.Message