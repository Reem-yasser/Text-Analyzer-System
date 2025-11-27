open System
open System.IO
open System.Windows.Forms
open System.Drawing

[<STAThread>]
[<EntryPoint>]
let main argv =
 
    let mainFont = new Font("Segoe UI", 10.0f, FontStyle.Regular)
    let headerFont = new Font("Segoe UI", 14.0f, FontStyle.Bold)
    let codeFont = new Font("Consolas", 10.0f, FontStyle.Regular)

    let primaryColor = Color.FromArgb(0, 122, 204)
    let secondaryColor = Color.WhiteSmoke
    let successColor = Color.FromArgb(40, 167, 69)

    let form = new Form(Text = "Text Analyzer Pro", Width = 900, Height = 720)
    form.BackColor <- secondaryColor
    form.StartPosition <- FormStartPosition.CenterScreen
    
    let styleButton (btn: Button) (bgColor: Color) =
        btn.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
        btn.BackColor <- bgColor
        btn.ForeColor <- Color.White
        btn.FlatStyle <- FlatStyle.Flat
        btn.FlatAppearance.BorderSize <- 0
        btn.Cursor <- Cursors.Hand


    let pnlHeader = new Panel(Dock = DockStyle.Top, Height = 60, BackColor = Color.White)
    let lblTitle = new Label(Text = "Text Analysis Dashboard", Top = 15, Left = 20, Width = 400, Height = 40)
    lblTitle.Font <- headerFont
    lblTitle.ForeColor <- Color.DarkSlateGray
    pnlHeader.Controls.Add(lblTitle)

    let lblInput = new Label(Text = "Input Text / Source File:", Top = 80, Left = 20, Width = 200)
    lblInput.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)
    
    let txtInput = new TextBox(Multiline = true, ScrollBars = ScrollBars.Vertical, Top = 105, Left = 20, Width = 840, Height = 180)
    txtInput.Font <- mainFont
    txtInput.BackColor <- Color.White
    txtInput.BorderStyle <- BorderStyle.FixedSingle
    txtInput.Text <- "Welcome to our Text Analyzer! \r\nLet's try analyzing some text.\r\n\r\nType anything here or upload a file to start..."

    let btnLoad = new Button(Text = "📂 Upload File", Top = 300, Left = 20, Width = 180, Height = 45)
    styleButton btnLoad Color.Gray

    let btnAnalyze = new Button(Text = "⚡ Run Analysis", Top = 300, Left = 210, Width = 180, Height = 45)
    styleButton btnAnalyze primaryColor

    let btnSave = new Button(Text = "💾 Export Report", Top = 300, Left = 400, Width = 180, Height = 45)
    styleButton btnSave successColor

    let lblResult = new Label(Text = "Analysis Results:", Top = 360, Left = 20, Width = 200)
    lblResult.Font <- new Font("Segoe UI", 9.0f, FontStyle.Bold)

    let txtResult = new TextBox(Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Top = 385, Left = 20, Width = 840, Height = 260)
    txtResult.Font <- codeFont
    txtResult.BackColor <- Color.FromArgb(30, 30, 30)
    txtResult.ForeColor <- Color.LightGreen
    txtResult.BorderStyle <- BorderStyle.FixedSingle


    btnLoad.Click.Add(fun _ -> 
        let openDialog = new OpenFileDialog()
        openDialog.Filter <- "Text Files|*.txt|All Files|*.*"
        if openDialog.ShowDialog() = DialogResult.OK then
            try txtInput.Text <- File.ReadAllText(openDialog.FileName)
            with | ex -> MessageBox.Show("Error: " + ex.Message) |> ignore
    )

    btnAnalyze.Click.Add(fun _ -> 
        let text = txtInput.Text
        if String.IsNullOrWhiteSpace(text) then
            MessageBox.Show("Please enter text first.") |> ignore
        else
            let words = Tokenizer.getWords text
            let sentences = Tokenizer.getSentences text
            let paragraphs = Tokenizer.getParagraphs text
            
            let wCount = words.Length
            let sCount = sentences.Length
            let pCount = paragraphs.Length
            
         
            let avgLen = Analyzer.calculateAverage wCount sCount
            let avgWordLen = Analyzer.calculateAverageWordLength words    // جديد
            let difficulty = Analyzer.estimateDifficulty avgLen avgWordLen // جديد
            let top10 = Analyzer.getTopWords words

          
            let resultStr = sprintf "=== SUMMARY REPORT ===\r\n\r\n[Counts]\r\nTotal Paragraphs:  %d\r\nTotal Sentences:   %d\r\nTotal Words:       %d\r\n\r\n[Readability Metrics]\r\nAvg Sentence Len:  %.2f words\r\nAvg Word Len:      %.2f characters\r\nDifficulty Level:  %s\r\n\r\n[Top 10 Keywords]\r\n" pCount sCount wCount avgLen avgWordLen difficulty
            
            let topWordsStr = 
                top10 |> Array.map (fun (w, c) -> sprintf " > %-15s : %d" w c) |> String.concat "\r\n"

            txtResult.Text <- resultStr + topWordsStr
    )

    btnSave.Click.Add(fun _ -> 
        let text = txtInput.Text
        if String.IsNullOrWhiteSpace(text) then
             MessageBox.Show("No data to save.") |> ignore
        else
            let saveDialog = new SaveFileDialog()
            saveDialog.Filter <- "JSON Files|*.json"
            saveDialog.FileName <- "AnalysisReport.json"

            if saveDialog.ShowDialog() = DialogResult.OK then
            
                let words = Tokenizer.getWords text
                let sentences = Tokenizer.getSentences text
                let paragraphs = Tokenizer.getParagraphs text
                
                let avgLen = Analyzer.calculateAverage words.Length sentences.Length
                let avgWordLen = Analyzer.calculateAverageWordLength words
                let difficulty = Analyzer.estimateDifficulty avgLen avgWordLen

                let topWordsConverted = 
                    Analyzer.getTopWords words
                    |> Array.map (fun (w, c) -> { FileHandler.Word = w; FileHandler.Frequency = c }) 
                    |> Array.toList

        
                let report = {
                    FileHandler.TotalWords = words.Length
                    FileHandler.TotalSentences = sentences.Length
                    FileHandler.TotalParagraphs = paragraphs.Length
                    FileHandler.AverageSentenceLength = avgLen
                    FileHandler.AverageWordLength = avgWordLen 
                    FileHandler.DifficultyLevel = difficulty   
                    FileHandler.TopWords = topWordsConverted
                }
                FileHandler.saveReportToJSON report saveDialog.FileName
                MessageBox.Show("Report exported successfully.") |> ignore
    )

    form.Controls.Add(pnlHeader)
    form.Controls.Add(lblInput)
    form.Controls.Add(txtInput)
    form.Controls.Add(btnLoad)
    form.Controls.Add(btnAnalyze)
    form.Controls.Add(btnSave)
    form.Controls.Add(lblResult)
    form.Controls.Add(txtResult)

    Application.Run(form)
    0