module Tokenizer

open System

let getWords (text: string) =
    let separators = [| 
        ' '; '\n'; '\r'; '\t'; 
        '.'; ','; ';'; ':'; 
        '-'; '_'; '/'; '\\'; 
        '('; ')'; '['; ']'; '{'; '}'; 
        '!'; '?'; '"'; '\'' 
    |]
    text.Split(separators, StringSplitOptions.RemoveEmptyEntries)


let getSentences (text: string) =
    let separators = [| '.'; '?'; '!' |]
    
    text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
   
    |> Array.filter (fun s -> not (String.IsNullOrWhiteSpace(s)))
  

let getParagraphs (text: string) =
    let separators = [| "\r\n"; "\n"; "\r" |]
    
    text.Split(separators, StringSplitOptions.RemoveEmptyEntries)

    |> Array.filter (fun p -> not (String.IsNullOrWhiteSpace(p)))