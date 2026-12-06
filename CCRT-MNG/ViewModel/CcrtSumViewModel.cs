using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Diagnostics;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using CCRT_MNG.Helpers;
using CCRT_MNG.Properties;
using System.Threading;


using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using CCRT_MNG.ViewModel;
using System.IO;
using System.Globalization;


namespace CCRT_MNG.ViewModel
{
    // INotifyDataErrorInfo
    /// <summary>
    /// ViewModel class for managing summary data and interactions in the CCRT application.
    /// </summary>
    class CcrtSumViewModel : ViewModelBase 
    {
        /// <summary>
        /// Service used for business logic and data handling.
        /// </summary>
        private readonly IService _service;
        

        private String _RapFileName;
        /// <summary>
        /// Gets or sets the name of the RAP file selected by the user.
        /// </summary>
        public String RapFileName
        {
            get { return _RapFileName; }
            set
            {
                _RapFileName = value;
                OnPropertyChanged("RapFileName");
            }
        }
        

        private String _ConflictualCore;

        /// <summary>
        /// Gets or sets the computed string representing the conflictual core.
        /// </summary>
        public String ConflictualCore
        {
            get { return _ConflictualCore; }
            set
            {
                _ConflictualCore = value;
                OnPropertyChanged("ConflictualCore");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CcrtSumViewModel"/> class.
        /// </summary>
        /// <param name="service">An instance of a service implementing <see cref="IService"/>.</param>
        public CcrtSumViewModel(IService service)
        {
            _service = service;
           
        }

        /// <summary>
        /// Opens a file dialog allowing the user to select a RAP file from their computer.
        /// The selected file path is then stored in <see cref="RapFileName"/>.
        /// </summary>
        /// <param name="sender">The event sender (not used).</param>
        /// <param name="e">Event arguments.</param>
        public void ExplorePCFile(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog ofd = new Microsoft.Win32.OpenFileDialog();
            //ofd.DefaultExt = ".docx";
            // ofd.Filter = "Word Documents Files (.docx) |*.docx";
            Nullable<bool> result = ofd.ShowDialog();
            if (result == false)
                return;
            RapFileName = ofd.FileName;
            //Process.Start("explorer.exe", Path.Combine(Globals.EXEPATH));
            int i = 1;
            i = 5 + 1;
            int j = 1;
            i = j + 5;

        }



        /// <summary>
        /// Saves summary analysis results to a CSV file in the same directory as the RAP input file.
        /// </summary>
        /// <param name="_RapFileName">Full path of the RAP input file, used to determine the output directory.</param>
        /// <param name="CodifierInitials">Initials of the codifier used in the filename.</param>
        /// <param name="strCODnumber">COD session number to identify the file.</param>
        /// <param name="evnCounterReal">Total number of events processed.</param>
        /// <param name="evnEncodeCounter">Number of encoded events.</param>
        /// <param name="evnAvgScore">Average score of all events.</param>
        /// <param name="top3RS">Indexes of the top 3 most frequent RS values.</param>
        /// <param name="RScounter">Frequencies of each RS value.</param>
        /// <param name="pervTop3RS">Prevalence of the top 3 RS values.</param>
        /// <param name="top3RO">Indexes of the top 3 most frequent RO values.</param>
        /// <param name="ROcounter">Frequencies of each RO value.</param>
        /// <param name="pervTop3RO">Prevalence of the top 3 RO values.</param>
        /// <param name="top3Wexp">Indexes of the top 3 most frequent Wexp (explicit wishes).</param>
        /// <param name="Wexpcounter">Frequencies of each Wexp value.</param>
        /// <param name="pervTop3Wexp">Prevalence of the top 3 Wexp values.</param>
        /// <param name="top3Winf">Indexes of the top 3 most frequent Winf (implicit wishes).</param>
        /// <param name="Winfcounter">Frequencies of each Winf value.</param>
        /// <param name="pervTop3Winf">Prevalence of the top 3 Winf values.</param>
        /// <param name="top3WSumExpInf">Indexes of the top 3 most frequent Wexp + Winf combinations.</param>
        /// <param name="WSumExpInfcounter">Frequencies of each WsumExpInf value.</param>
        /// <param name="pervTop3WSumExpInf">Prevalence of the top 3 WsumExpInf values.</param>
        public void SavingMainOutTOCsvFile(string _RapFileName, string CodifierInitials, string strCODnumber,
                            int evnCounterReal, int evnEncodeCounter, double evnAvgScore,
                            int[] top3RS, int[] RScounter, double[] pervTop3RS,
                            int[] top3RO, int[] ROcounter, double[] pervTop3RO,
                            int[] top3Wexp, int[] Wexpcounter, double[] pervTop3Wexp,
                            int[] top3Winf, int[] Winfcounter, double[] pervTop3Winf,
                            int[] top3WSumExpInf, int[] WSumExpInfcounter, double[] pervTop3WSumExpInf)
        {
            // Costruzione del nome del file
            var timestamp = DateTimeOffset.Now.ToString("yyyyMMdd_HHmm");
            string filename_main_out = timestamp + "_main_out_" + CodifierInitials + "_" + strCODnumber + "_sum" + ".csv";

            // Estrazione del percorso del file
            FileInfo fi = new FileInfo(_RapFileName);
            string directoryName = fi.DirectoryName;

            // Creazione dello StreamWriter
            using (StreamWriter sw = new StreamWriter(directoryName + "\\" + filename_main_out))
            {
                    // Scrittura dell'intestazione del CSV
                    sw.WriteLine("RAP: " + filename_main_out);
                    sw.WriteLine("EvnTot, EncodEvn, EvnAvgScore," +
                        "RS1max,Freq(RS1 MAX),Perv RS1,RS2 MAX,Freq(RS2 MAX),Perv RS2,RS3 MAX,Freq(RS3 MAX),Perv RS3," +
                        "RO1 MAX,Freq(RO1 MAX),Perv RO1,RO2 MAX,Freq(RO2 MAX),Perv RO2,RO3 MAX,Freq(RO3 MAX),Perv RO3," +
                        "Wexp1 MAX,Freq(Wexp1 MAX),Perv Wexp1,Wexp2 MAX,Freq(Wexp2 MAX),Perv Wexp2,Wexp3 MAX,Freq(Wexp3 MAX), Perv Wexp3," +
                        "Wimp1 MAX,Freq(Wimp1 MAX),Perv Wimp1,Wimp2 MAX,Freq(Wimp2 MAX),Perv Wimp2,Wimp3 MAX,Freq(Wimp3 MAX),Perv Wimp3," +
                        "(Wimp1 + Wexp1) MAX,Freq(Wimp1 + Wexp1 MAX),Perv(Wimp1 + Wexp1)," +
                        "(Wimp2 + Wexp2)MAX,Freq(Wimp2 + Wexp2 MAX),Perv(Wimp2 + Wexp2)," +
                        "(Wimp3 + Wexp3) MAX,Freq(Wimp3 + Wexp3 MAX),Perv(Wimp3 + Wexp3)");


                //devo controllare i valori e salvarli in delle variabili di passaggio prima di scriverli nel file
                int RS1max = (int)(top3RS[0] + 1);
                //operatore ternario
                int freqRS1Max = top3RS[0] >= 0 ? (int)RScounter[top3RS[0]] : 0;

                int RS2max = (int)(top3RS[1] + 1);
                //operatore ternario
                int freqRS2Max = top3RS[1] >= 0 ? (int)RScounter[top3RS[1]] : 0;

                int RS3max = (int)(top3RS[2] + 1);
                //operatore ternario
                int freqRS3Max = top3RS[2] >= 0 ? (int)RScounter[top3RS[2]] : 0;

                int RO1max = (int)(top3RO[0] + 1);
                //operatore ternario
                int freqRO1Max = top3RO[0] >= 0 ? (int)ROcounter[top3RO[0]] : 0;

                int RO2max = (int)(top3RO[1] + 1);
                //operatore ternario
                int freqRO2Max = top3RO[1] >= 0 ? (int)ROcounter[top3RO[1]] : 0;

                int RO3max = (int)(top3RO[2] + 1);
                //operatore ternario
                int freqRO3Max = top3RO[2] >= 0 ? (int)ROcounter[top3RO[2]] : 0;


                int Wexp1max = (int)(top3Wexp[0] + 1);
                //operatore ternario
                int freqWexp1Max = top3Wexp[0] >= 0 ? (int)Wexpcounter[top3Wexp[0]] : 0;

                int Wexp2max = (int)(top3Wexp[1] + 1);
                //operatore ternario
                int freqWexp2Max = top3Wexp[1] >= 0 ? (int)Wexpcounter[top3Wexp[1]] : 0;

                int Wexp3max = (int)(top3RO[2] + 1);
                //operatore ternario
                int freqWexp3Max = top3Wexp[2] >= 0 ? (int)Wexpcounter[top3Wexp[2]] : 0;

                int Winf1max = (int)(top3Winf[0] + 1);
                //operatore ternario
                int freqWinf1Max = top3Winf[0] >= 0 ? (int)Winfcounter[top3Winf[0]] : 0;

                int Winf2max = (int)(top3Winf[1] + 1);
                //operatore ternario
                int freqWinf2Max = top3Winf[1] >= 0 ? (int)Winfcounter[top3Winf[1]] : 0;

                int Winf3max = (int)(top3Winf[2] + 1);
                //operatore ternario
                int freqWinf3Max = top3Winf[2] >= 0 ? (int)Winfcounter[top3Winf[2]] : 0;

                int WSumExpInf1max = (int)(top3WSumExpInf[0] + 1);
                //operatore ternario
                int freqWSumExpInf1Max = top3WSumExpInf[0] >= 0 ? (int)WSumExpInfcounter[top3WSumExpInf[0]] : 0;

                int WSumExpInf2max = (int)(top3WSumExpInf[1] + 1);
                //operatore ternario
                int freqWSumExpInf2Max = top3WSumExpInf[1] >= 0 ? (int)WSumExpInfcounter[top3WSumExpInf[1]] : 0;

                int WSumExpInf3max = (int)(top3WSumExpInf[2] + 1);
                //operatore ternario
                int freqWSumExpInf3Max = top3WSumExpInf[2] >= 0 ? (int)WSumExpInfcounter[top3WSumExpInf[2]] : 0;



                // Scrittura dei dati (conversione a formato CSV)

                sw.WriteLine((evnCounterReal) + "," + evnEncodeCounter + "," + evnAvgScore.ToString(CultureInfo.InvariantCulture) + "," +
                            RS1max + "," + freqRS1Max + "," + pervTop3RS[0].ToString(CultureInfo.InvariantCulture) + "," +
                            RS2max + "," + freqRS2Max + "," + pervTop3RS[1].ToString(CultureInfo.InvariantCulture) + "," +
                            RS3max + "," + freqRS3Max + "," + pervTop3RS[2].ToString(CultureInfo.InvariantCulture) + "," +
                            RO1max + "," + freqRO1Max + "," + pervTop3RO[0].ToString(CultureInfo.InvariantCulture) + "," +
                            RO2max + "," + freqRO2Max + "," + pervTop3RO[1].ToString(CultureInfo.InvariantCulture) + "," +
                            RO3max + "," + freqRO3Max + "," + pervTop3RO[2].ToString(CultureInfo.InvariantCulture) + "," +
                            Wexp1max + "," + freqWexp1Max + "," + pervTop3Wexp[0].ToString(CultureInfo.InvariantCulture) + "," +
                            Wexp2max + "," + freqWexp2Max + "," + pervTop3Wexp[1].ToString(CultureInfo.InvariantCulture) + "," +
                            Wexp3max + "," + freqWexp3Max + "," + pervTop3Wexp[2].ToString(CultureInfo.InvariantCulture) + "," +
                            Winf1max + "," + freqWinf1Max + "," + pervTop3Winf[0].ToString(CultureInfo.InvariantCulture) + "," +
                            Winf2max + "," + freqWinf2Max + "," + pervTop3Winf[1].ToString(CultureInfo.InvariantCulture) + "," +
                            Winf3max + "," + freqWinf3Max + "," + pervTop3Winf[2].ToString(CultureInfo.InvariantCulture) + "," +
                            WSumExpInf1max + "," + freqWSumExpInf1Max + "," + pervTop3WSumExpInf[0].ToString(CultureInfo.InvariantCulture) + "," +
                            WSumExpInf2max + "," + freqWSumExpInf2Max + "," + pervTop3WSumExpInf[1].ToString(CultureInfo.InvariantCulture) + "," +
                            WSumExpInf3max + "," + freqWSumExpInf3Max + "," + pervTop3WSumExpInf[2].ToString(CultureInfo.InvariantCulture) + ","
                            );
                               

                }
        }
        /// <summary>
        /// Saves raw data to a CSV file in the same directory as the RAP input file.
        /// </summary>
        /// <param name="_RapFileName">Full path of the RAP input file, used to determine the output directory.</param>
        /// <param name="CodifierInitials">Initials of the codifier used in the filename.</param>
        /// <param name="strCODnumber">COD session number to identify the file.</param>
        /// <param name="evnCounterReal">Total number of events processed.</param>
    
     
        public void SavingRawDataTOCsvFile(string _RapFileName, string CodifierInitials, string strCODnumber, string strCODtime,
            RapHelper.RapEvent[] rapSum, int evnCounterReal)
        {
            // Costruzione del nome del file
            var timestamp = DateTimeOffset.Now.ToString("yyyyMMdd_HHmm");
            string filename_raw_data = timestamp + "_raw_data_" + CodifierInitials + "_" + strCODnumber + "_" + strCODtime + "_sum" + ".csv";

            // Estrazione del percorso del file
            FileInfo fi = new FileInfo(_RapFileName);
            string directoryName = fi.DirectoryName;

            // Creazione dello StreamWriter
            using (StreamWriter sw = new StreamWriter(directoryName + "\\" + filename_raw_data))
            {
                // Intestazione del CSV
                sw.WriteLine("COD,Time,Evn_num,Evn_score," +
                             "RS1,RS2,RS3,RS4,RS5,RS6,RS7,RS8," +
                             "RO1,RO2,RO3,RO4,RO5,RO6,RO7,RO8," +
                             "Wexp1,Wexp2,Wexp3,Wexp4,Wexp5,Wexp6,Wexp7,Wexp8," +
                             "Wimp1,Wimp2,Wimp3,Wimp4,Wimp5,Wimp6,Wimp7,Wimp8");

                for (int i = 0; i < evnCounterReal; i++)
                {
                    RapHelper.RapEvent ev = rapSum[i];

                    // Dati iniziali
                    string line = $"{strCODnumber},{strCODtime},{i + 1},{ev.EvnScore.ToString(CultureInfo.InvariantCulture)},";

                    // Funzione interna per convertire un array in 1/0
                    string ConvertArray(int[] arr)
                    {
                        return string.Join(",", arr.Select(v => v >= 1 ? "1" : "0"));
                    }

                    // Aggiungi le 4 serie convertite
                    line += ConvertArray(ev.Rs) + ",";
                    Console.WriteLine("RS raw: " + string.Join(",", ev.Rs));
                    Console.WriteLine("RS converted: " + ConvertArray(ev.Rs));

                    line += ConvertArray(ev.Ro) + ",";
                    line += ConvertArray(ev.Wexp) + ",";
                    line += ConvertArray(ev.Winf);

                    sw.WriteLine(line);
                }


            }
        }

        /// <summary>
        /// Summarizes the RAP (Relational Anecdote Paradigm) by extracting and processing comments from a Word document.
        /// Calculates frequencies, scores, and top categories to be saved in a CSV file.
        /// </summary>
        /// <param name="sender">The sender of the event (unused).</param>
        /// <param name="e">Event arguments.</param>
        public void SummarizeRAPold(object sender, RoutedEventArgs e)
        {
            // Initials of the codifier
            String CodifierInitials = "";

            // Initialize the number of EVN elements found in the RAP
            int evnCounter = -1;
            // evnCounterReal is not zero-based
            int evnCounterReal = 0;
            // Initialize the number of codifiable EVN elements found in the RAP
            int evnEncodeCounter = 0;
            // Initialize the average score of the episodes
            double evnAvgScore = 0.0;

            // Arrays for storing top 3 indexes of each coding category
            var top3RS = new int[3];
            var top3RO = new int[3];
            var top3Winf = new int[3];
            var top3Wexp = new int[3];
            var top3WSumExpInf = new int[3];


            // Arrays to calculate the pervasiveness of the top 3 categories
            Double[] pervTop3RS = new Double[3];
            Double[] pervTop3RO = new Double[3];
            Double[] pervTop3Winf = new Double[3];
            Double[] pervTop3Wexp = new Double[3];
            Double[] pervTop3WSumExpInf = new Double[3];


            // One RAP consists of 10 RapEvent classes
            // RapSum is an array of structures to hold up to 10 events
            RapHelper.RapEvent[] RapSum = new RapHelper.RapEvent[10];


            // Initialization of the RapSum array
            for (int a = 0; a < RapSum.Length; a++)
            {
                // Arrays inside RapEvent are initialized to zero in the constructor
                RapSum[a] = new RapHelper.RapEvent();
            }


            // Use the filename to find the codifier number
            // Search for the number immediately following "COD" (case insensitive)
            string strCODnumber = Regex.Match(_RapFileName, @"COD(\d+)", RegexOptions.IgnoreCase).Groups[1].Value;
            //Salvo il primo numero che è presente nel nome del file, cosi ho il numero della COD

            // Check if a valid number is found in the filename and try converting it to int
            if (!string.IsNullOrEmpty(strCODnumber) && int.TryParse(strCODnumber, out int CODnumber))
            {
                // Conversione riuscita, CODnumber è utilizzabile
                Console.WriteLine($"COD number: {CODnumber}");
            }
            else
            {
                // Handle the case where no valid number was found
                MessageBoxResult error;

                error = MessageBox.Show("Errore: nessun numero valido trovato nel nome del file", "Confirmation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string strCODtime = Regex.Match(_RapFileName, @"COD.*?(T\d+)", RegexOptions.IgnoreCase).Groups[1].Value;
            if (!string.IsNullOrEmpty(strCODtime) && Regex.IsMatch(strCODtime, @"^T\d+$"))
            {
                // timepoint valido, es. "T0", "T1", "T123"
                Console.WriteLine($"Timepoint: {strCODtime}");
             }
            else
            {
                // Nessun timepoint valido trovato
                MessageBoxResult error;
                     error = MessageBox.Show("Errore: nessun timepoint valido trovato nel nome del file", "Errore", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            // For each comment, read and save the data into an open CSV file
            try
            {

                using (WordprocessingDocument wordDoc =
               WordprocessingDocument.Open(_RapFileName, false))
                {
                    WordprocessingCommentsPart commentsPart =
                        wordDoc.MainDocumentPart.WordprocessingCommentsPart;

                    bool skipEvent = true;

                    if (commentsPart != null && commentsPart.Comments != null)
                    {
                        foreach (Comment comment in commentsPart.Comments.Elements<Comment>())                     
                        {

                            foreach (string search in RapHelper.searchlist)
                            {
                                MatchCollection matches = Regex.Matches(comment.InnerText, $@"\b{Regex.Escape(search)}[\s_A-Z]*\s*(\d+)");

                                foreach (Match match in matches)
                                {
                                    // Convert number to zero-based index
                                    int result = int.Parse(match.Groups[1].Value) - 1;

                                    if (search.Contains("EVN"))
                                    {
                                        skipEvent = false;

                                        evnCounter = result;
                                        double? score = _service.ExtractLastNumber(comment.InnerText);

                                        if (evnCounter >= RapSum.Length)
                                        {
                                            skipEvent = true;
                                        }
                                        else
                                        {

                                            if (evnCounter >= 0)
                                            {
                                                // Round to 1 decimal. If no value found, set score to 0
                                                RapSum[evnCounter].EvnScore = Math.Round(score ?? 0.0, 1);

                                                if (RapSum[evnCounter].EvnScore < 2.5)
                                                {
                                                    // If score is below 2.5, skip this event
                                                    skipEvent = true;
                                                }
                                                else
                                                {
                                                    // Increase the number of codifiable events
                                                    evnEncodeCounter++;
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(CodifierInitials))
                                        {
                                            // Save codifier initials if not already stored
                                            CodifierInitials = Regex.Match(comment.InnerText, @"^\S+").Value;
                                        }

                                        if (!skipEvent)
                                        {
                                            if (search.Contains("RS") && result >= 0 && result < 8)
                                            {
                                                if (evnCounter < 0)
                                                {
                                                    MessageBox.Show("Error in the event comment. The string must be EVN", "Confirmation", MessageBoxButton.OK, MessageBoxImage.Information);
                                                    return;
                                                }
                                                else if (evnCounter < 10)
                                                {
                                                    RapSum[evnCounter].Rs[result]++;
                                                }
                                            }
                                            else if (search.Contains("RO") && result >= 0 && result < 8)
                                            {
                                                RapSum[evnCounter].Ro[result]++;
                                            }
                                            else if (search.Contains(" W ") && result >= 0 && result < 8)
                                            {
                                                RapSum[evnCounter].Wexp[result]++;
                                            }
                                            else if (search.Contains(" (W) ") && result >= 0 && result < 8)
                                            {
                                                RapSum[evnCounter].Winf[result]++;
                                            }
                                        }
                                    }
                                }
                            }

                        }
                    }

                    // Calculate the average score of the present events
                    for (int a = 0; a < RapSum.Count(); a++)
                    {
                        evnAvgScore += RapSum[a].EvnScore;
                    }

                    //if there are more than 10 events in the RAP, cut the events 
                    if (evnCounter > 10)
                    {
                        //(evnCounter is zero - based)
                        evnCounter = 9;
                    }

                    // Store the average score, rounded to 1 decimal
                    // Add one because evnCounter is zero-based
                    evnCounterReal = evnCounter + 1;
                    evnAvgScore = Math.Round(evnAvgScore/(evnCounterReal), 1);

                    // The rest of the code calculates top 3 categories per domain
                    // and the corresponding pervasiveness

                    //initialization
                    int[] RScounter = new int[8];
                    int[] ROcounter = new int[8];
                    int[] Winfcounter = new int[8];
                    int[] Wexpcounter = new int[8];
                    int[] WSumExpInfcounter = new int[8];

                    for (int a = 0; a < RapSum.Count(); a++)
                    {
                        RapHelper.RapEvent evn = RapSum[a];

                        for (int j = 0; j < 8; j++)
                        {
                            // For each event, if it is associated with a code from a specific category,
                            // the frequency count for that category is incremented

                            RScounter[j] += evn.Rs[j] > 0 ? 1 : 0;
                            ROcounter[j] += evn.Ro[j] > 0 ? 1 : 0;   
                            Wexpcounter[j] += evn.Wexp[j] > 0 ? 1 : 0;
                            Winfcounter[j] += evn.Winf[j] > 0 ? 1 : 0;
                            // I will first insert the exp, followed by the inf
                            WSumExpInfcounter[j] += evn.Wexp[j] > 0 ? 1 : 0;
                            WSumExpInfcounter[j] += evn.Winf[j] > 0 ? 1 : 0;
                        }
                    }

                    // Select the first three indices of the array with the highest values, which will be RS1max, RS2max, RS3max
                    // In case of a tie
                    Random rnd = new Random();
                    var topIndicesRS = RScounter
                         .Select((value, idx) => new { Value = value, Index = idx })
                         .Where(x => x.Value > 0)  // Consider only values greater than zero
                         .OrderByDescending(x => x.Value)
                         .ThenBy(x => rnd.Next()) // Break ties randomly
                         .Select(x => x.Index)
                         .ToList();// Convert to a list to facilitate duplication

                    if (topIndicesRS.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesRS.Count < 3)
                        {
                            // Duplicate the last available one
                            topIndicesRS.Add(topIndicesRS[topIndicesRS.Count - 1]); 
                        }

                    

                        // Converti in array
                        top3RS = topIndicesRS.Take(3).ToArray();

                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3RS[i] >= 0 && top3RS[i] < RScounter.Length)
                            {
                                pervTop3RS[i] = Math.Round((Double)(RScounter[top3RS[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3RS[i] = 0.0;
                            }

                        }
                    } else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3RS[i] = -1;
                            pervTop3RS[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 RS con i valori più alti sono: " + string.Join(", ", top3RS));
                   

                    rnd = new Random();
                    var topIndicesRO = ROcounter
                      .Select((value, idx) => new { Value = value, Index = idx })
                      .Where(x => x.Value > 0)  // Consider only values greater than zero
                      .OrderByDescending(x => x.Value)
                      .ThenBy(x => rnd.Next()) // Break ties randomly
                      .Select(x => x.Index)
                      .ToList(); // Convert to a list to facilitate duplication

                    if (topIndicesRO.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesRO.Count < 3)
                        {
                            // Duplicate the last available one
                            topIndicesRO.Add(topIndicesRO[topIndicesRO.Count - 1]); 
                        }
                    

                        // Convert to an array
                        top3RO = topIndicesRO.Take(3).ToArray();

                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3RO[i] >= 0 && top3RO[i] < ROcounter.Length)
                            {
                                pervTop3RO[i] = Math.Round((Double)(ROcounter[top3RO[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3RO[i] = 0.0;
                            }

                        }
                    } else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3RO[i] = -1;
                            pervTop3RO[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 RO con i valori più alti sono: " + string.Join(", ", top3RO));

                  

                    rnd = new Random();
                    var topIndicesWexp = Wexpcounter
                           .Select((value, idx) => new { Value = value, Index = idx })
                           .Where(x => x.Value > 0)  // Consider only values greater than zero
                           .OrderByDescending(x => x.Value)
                           .ThenBy(x => rnd.Next()) // Break ties randomly
                           .Select(x => x.Index)
                           .ToList(); // Convert to a list to facilitate duplication

                    //se Wexpcounter non contiene nulla, allora la lista topIndicesWexp è nulla 
                    // e non posso usarla, devo controllare questa situazione
                    if (topIndicesWexp.Any())
                    {

                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesWexp.Count < 3)
                        {
                            // Duplicate the last available one
                            topIndicesWexp.Add(topIndicesWexp[topIndicesWexp.Count - 1]);
                        }


                        
                         // Convert to an array
                         top3Wexp = topIndicesWexp.Take(3).ToArray();


                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3Wexp[i] >= 0 && top3Wexp[i] < Wexpcounter.Length)
                            {
                                pervTop3Wexp[i] = Math.Round((Double)(Wexpcounter[top3Wexp[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3Wexp[i] = 0.0;
                            }

                        }
                        
                                                
                    } else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3Wexp[i] = -1;
                            pervTop3Wexp[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 Wexp con i valori più alti sono: " + string.Join(", ", top3Wexp));



                    rnd = new Random();

                    var topIndicesWinf = Winfcounter
                        .Select((value, idx) => new { Value = value, Index = idx })
                        .Where(x => x.Value > 0)  // Consider only values greater than zero
                        .OrderByDescending(x => x.Value)
                        .ThenBy(x => rnd.Next()) // Break ties randomly
                        .Select(x => x.Index)
                        .ToList(); // Convert to a list to facilitate duplication

                    if (topIndicesWinf.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesWinf.Count < 3 && topIndicesWinf.Count > 0)
                        {
                            // Duplicate the last available one
                            topIndicesWinf.Add(topIndicesWinf[topIndicesWinf.Count - 1]); 
                        }

                    
                        // Convert to an array
                        top3Winf = topIndicesWinf.Take(3).ToArray();


                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3Winf[i] >= 0 && top3Winf[i] < Winfcounter.Length)
                            {
                                pervTop3Winf[i] = Math.Round((Double)(Winfcounter[top3Winf[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3Winf[i] = 0.0;
                            }

                        }
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3Winf[i] = -1;
                            pervTop3Winf[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 Winf con i valori più alti sono: " + string.Join(", ", top3Winf));
                    



                    rnd = new Random();
                    var topIndicesWSumExpInf = WSumExpInfcounter
                         .Select((value, idx) => new { Value = value, Index = idx })
                         .Where(x => x.Value > 0)  // Consider only values greater than zero
                         .OrderByDescending(x => x.Value)
                         .ThenBy(x => rnd.Next()) // Break ties randomly
                         .Select(x => x.Index)
                         .ToList(); // Convert to a list to facilitate duplication

                    if (topIndicesWSumExpInf.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesWSumExpInf.Count < 3)
                        {
                            topIndicesWSumExpInf.Add(topIndicesWSumExpInf[topIndicesWSumExpInf.Count - 1]); // Duplica l'ultimo disponibile
                        }


                    
                        // Convert to an array
                        top3WSumExpInf = topIndicesWSumExpInf.Take(3).ToArray();

                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3WSumExpInf[i] >= 0 && top3WSumExpInf[i] < WSumExpInfcounter.Length)
                            {
                                pervTop3WSumExpInf[i] = Math.Round((Double)(WSumExpInfcounter[top3WSumExpInf[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3WSumExpInf[i] = 0.0;
                            }

                        }
                    } else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3WSumExpInf[i] = -1;
                            pervTop3WSumExpInf[i] = 0.0;
                        }
                    }
                    Console.WriteLine("I 3 SumWexpInf con i valori più alti sono: " + string.Join(", ", top3WSumExpInf));

                    // Generate the text string for the CCRT to be shown in the interface
                    // Save the Conflictual Core in a visible text field
                    var resourceManager = new System.Resources.ResourceManager("CCRT_MNG.Properties.Strings", typeof(CCRT_MNG.Properties.Strings).Assembly);


                    ConflictualCore = string.Format(Strings.ConflictualCore,
                        resourceManager.GetString("W" + top3WSumExpInf[0]),
                        resourceManager.GetString("RO" + top3RO[0]),
                        resourceManager.GetString("RS" + top3RS[0]));


                    // FILE WRITING <yyyymmdd_hhmm>_main_out_<EncoderCode><id>_sum.csv
                    SavingMainOutTOCsvFile(_RapFileName, CodifierInitials, strCODnumber, evnCounterReal, evnEncodeCounter, evnAvgScore,
                                             top3RS, RScounter, pervTop3RS, top3RO, ROcounter, pervTop3RO,
                                          top3Wexp, Wexpcounter, pervTop3Wexp, top3Winf, Winfcounter, pervTop3Winf,
                                         top3WSumExpInf, WSumExpInfcounter, pervTop3WSumExpInf);

                   // string strCODtime = "1";

                    SavingRawDataTOCsvFile(_RapFileName, CodifierInitials, strCODnumber, strCODtime , RapSum, evnCounterReal);

                }
            }
            catch(Exception err)
            {
                MessageBoxResult error;

                error = MessageBox.Show("Error: " + err.Message, "Confirmation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
        }

        public void SummarizeRAP(object sender, RoutedEventArgs e)
        {
            // Initials of the codifier
            String CodifierInitials = "";

            // Initialize the number of EVN elements found in the RAP
            int evnCounter = -1;
            // evnCounterReal is not zero-based
            int evnCounterReal = 0;
            // Initialize the number of codifiable EVN elements found in the RAP
            int evnEncodeCounter = 0;
            // Initialize the average score of the episodes
            double evnAvgScore = 0.0;

            // Arrays for storing top 3 indexes of each coding category
            var top3RS = new int[3];
            var top3RO = new int[3];
            var top3Winf = new int[3];
            var top3Wexp = new int[3];
            var top3WSumExpInf = new int[3];


            // Arrays to calculate the pervasiveness of the top 3 categories
            Double[] pervTop3RS = new Double[3];
            Double[] pervTop3RO = new Double[3];
            Double[] pervTop3Winf = new Double[3];
            Double[] pervTop3Wexp = new Double[3];
            Double[] pervTop3WSumExpInf = new Double[3];


            // One RAP consists of 10 RapEvent classes
            // RapSum is an array of structures to hold up to 10 events
            RapHelper.RapEvent[] RapSum = new RapHelper.RapEvent[10];


            // Initialization of the RapSum array
            for (int a = 0; a < RapSum.Length; a++)
            {
                // Arrays inside RapEvent are initialized to zero in the constructor
                RapSum[a] = new RapHelper.RapEvent();
            }


            // Use the filename to find the codifier number
            // Search for the number immediately following "COD" (case insensitive)
            string strCODnumber = Regex.Match(_RapFileName, @"COD(\d+)", RegexOptions.IgnoreCase).Groups[1].Value;
            //Salvo il primo numero che è presente nel nome del file, cosi ho il numero della COD

            // Check if a valid number is found in the filename and try converting it to int
            if (!string.IsNullOrEmpty(strCODnumber) && int.TryParse(strCODnumber, out int CODnumber))
            {
                // Conversione riuscita, CODnumber è utilizzabile
                Console.WriteLine($"COD number: {CODnumber}");
            }
            else
            {
                // Handle the case where no valid number was found
                MessageBoxResult error;

                error = MessageBox.Show("Errore: nessun numero valido trovato nel nome del file", "Confirmation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string strCODtime = Regex.Match(_RapFileName, @"COD.*?(T\d+)", RegexOptions.IgnoreCase).Groups[1].Value;
            if (!string.IsNullOrEmpty(strCODtime) && Regex.IsMatch(strCODtime, @"^T\d+$"))
            {
                // timepoint valido, es. "T0", "T1", "T123"
                Console.WriteLine($"Timepoint: {strCODtime}");
            }
            else
            {
                // Nessun timepoint valido trovato
                MessageBoxResult error;
                error = MessageBox.Show("Errore: nessun timepoint valido trovato nel nome del file", "Errore", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            // For each comment, read and save the data into an open CSV file
            try
            {

                using (WordprocessingDocument wordDoc =
               WordprocessingDocument.Open(_RapFileName, false))
                {
                    WordprocessingCommentsPart commentsPart =
                        wordDoc.MainDocumentPart.WordprocessingCommentsPart;

                   

                    if (commentsPart != null && commentsPart.Comments != null)
                    {
                        bool skipEvent = true;

                        foreach (Comment comment in commentsPart.Comments.Elements<Comment>())
                        {
                            string text = comment.InnerText;

                         
                            // === Estrazione EVN ===
                            Match evnMatch = Regex.Match(text, @"\bEVN[\s_A-Z]*\s*(\d+)");
                            if (evnMatch.Success)
                            {
                                evnCounter = int.Parse(evnMatch.Groups[1].Value) - 1;
                                double? score = _service.ExtractLastNumber(text);

                                if (evnCounter >= 0 && evnCounter < RapSum.Length)
                                {
                                    RapSum[evnCounter].EvnScore = Math.Round(score ?? 0.0, 1);

                                    if (RapSum[evnCounter].EvnScore >= 2.5)
                                    {
                                        skipEvent = false;
                                        evnEncodeCounter++;
                                    } else
                                    {
                                        skipEvent = true;
                                    }
                                } else
                                {
                                    skipEvent = true;
                                }
                               
                            }

                            // === Se evento valido, processa tutto il resto ===
                            if (!skipEvent)
                            {
                                if (string.IsNullOrEmpty(CodifierInitials))
                                {
                                    CodifierInitials = Regex.Match(text, @"^\S+").Value;
                                }

                                // RS
                                foreach (Match match in Regex.Matches(text, @"\bRS[\s_A-Z]*\s*(\d+)"))
                                {
                                    int index = int.Parse(match.Groups[1].Value) - 1;
                                    if (index >= 0 && index < 8 && evnCounter >= 0 && evnCounter < 10)
                                    {
                                        RapSum[evnCounter].Rs[index]++;
                                    }
                                }

                                // RO
                                foreach (Match match in Regex.Matches(text, @"\bRO[\s_A-Z]*\s*(\d+)"))
                                {
                                    int index = int.Parse(match.Groups[1].Value) - 1;
                                    if (index >= 0 && index < 8)
                                    {
                                        RapSum[evnCounter].Ro[index]++;
                                    }
                                }

                                // W (senza parentesi)
                                foreach (Match match in Regex.Matches(text, @"(?<!\()W(?!\))[\s_A-Z]*\s*(\d+)"))
                                {
                                    int index = int.Parse(match.Groups[1].Value) - 1;
                                    if (index >= 0 && index < 8)
                                    {
                                        RapSum[evnCounter].Wexp[index]++;
                                    }
                                }

                                // (W)
                                foreach (Match match in Regex.Matches(text, @"\(W\)[\s_A-Z]*\s*(\d+)"))
                                {
                                    int index = int.Parse(match.Groups[1].Value) - 1;
                                    if (index >= 0 && index < 8)
                                    {
                                        RapSum[evnCounter].Winf[index]++;
                                    }
                                }
                            }
                        }

                    }
                    // Calculate the average score of the present events
                    for (int a = 0; a < RapSum.Count(); a++)
                    {
                        evnAvgScore += RapSum[a].EvnScore;
                    }

                    //if there are more than 10 events in the RAP, cut the events 
                    if (evnCounter >= 10)
                    {
                        //(evnCounter is zero - based)
                        evnCounter = 9;
                    }

                    // Store the average score, rounded to 1 decimal
                    // Add one because evnCounter is zero-based
                    evnCounterReal = evnCounter + 1;
                    evnAvgScore = Math.Round(evnAvgScore / (evnCounterReal), 1);

                    // The rest of the code calculates top 3 categories per domain
                    // and the corresponding pervasiveness

                    //initialization
                    int[] RScounter = new int[8];
                    int[] ROcounter = new int[8];
                    int[] Winfcounter = new int[8];
                    int[] Wexpcounter = new int[8];
                    int[] WSumExpInfcounter = new int[8];

                    for (int a = 0; a < RapSum.Count(); a++)
                    {
                        RapHelper.RapEvent evn = RapSum[a];

                        for (int j = 0; j < 8; j++)
                        {
                            // For each event, if it is associated with a code from a specific category,
                            // the frequency count for that category is incremented

                            RScounter[j] += evn.Rs[j] > 0 ? 1 : 0;
                            ROcounter[j] += evn.Ro[j] > 0 ? 1 : 0;
                            Wexpcounter[j] += evn.Wexp[j] > 0 ? 1 : 0;
                            Winfcounter[j] += evn.Winf[j] > 0 ? 1 : 0;
                            // I will first insert the exp, followed by the inf
                            WSumExpInfcounter[j] += evn.Wexp[j] > 0 ? 1 : 0;
                            WSumExpInfcounter[j] += evn.Winf[j] > 0 ? 1 : 0;
                        }
                    }

                    // Select the first three indices of the array with the highest values, which will be RS1max, RS2max, RS3max
                    // In case of a tie
                    Random rnd = new Random();
                    var topIndicesRS = RScounter
                         .Select((value, idx) => new { Value = value, Index = idx })
                         .Where(x => x.Value > 0)  // Consider only values greater than zero
                         .OrderByDescending(x => x.Value)
                         .ThenBy(x => rnd.Next()) // Break ties randomly
                         .Select(x => x.Index)
                         .ToList();// Convert to a list to facilitate duplication

                    if (topIndicesRS.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesRS.Count < 3)
                        {
                            // Duplicate the last available one
                            topIndicesRS.Add(topIndicesRS[topIndicesRS.Count - 1]);
                        }



                        // Converti in array
                        top3RS = topIndicesRS.Take(3).ToArray();

                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3RS[i] >= 0 && top3RS[i] < RScounter.Length)
                            {
                                pervTop3RS[i] = Math.Round((Double)(RScounter[top3RS[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3RS[i] = 0.0;
                            }

                        }
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3RS[i] = -1;
                            pervTop3RS[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 RS con i valori più alti sono: " + string.Join(", ", top3RS));


                    rnd = new Random();
                    var topIndicesRO = ROcounter
                      .Select((value, idx) => new { Value = value, Index = idx })
                      .Where(x => x.Value > 0)  // Consider only values greater than zero
                      .OrderByDescending(x => x.Value)
                      .ThenBy(x => rnd.Next()) // Break ties randomly
                      .Select(x => x.Index)
                      .ToList(); // Convert to a list to facilitate duplication

                    if (topIndicesRO.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesRO.Count < 3)
                        {
                            // Duplicate the last available one
                            topIndicesRO.Add(topIndicesRO[topIndicesRO.Count - 1]);
                        }


                        // Convert to an array
                        top3RO = topIndicesRO.Take(3).ToArray();

                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3RO[i] >= 0 && top3RO[i] < ROcounter.Length)
                            {
                                pervTop3RO[i] = Math.Round((Double)(ROcounter[top3RO[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3RO[i] = 0.0;
                            }

                        }
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3RO[i] = -1;
                            pervTop3RO[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 RO con i valori più alti sono: " + string.Join(", ", top3RO));



                    rnd = new Random();
                    var topIndicesWexp = Wexpcounter
                           .Select((value, idx) => new { Value = value, Index = idx })
                           .Where(x => x.Value > 0)  // Consider only values greater than zero
                           .OrderByDescending(x => x.Value)
                           .ThenBy(x => rnd.Next()) // Break ties randomly
                           .Select(x => x.Index)
                           .ToList(); // Convert to a list to facilitate duplication

                    //se Wexpcounter non contiene nulla, allora la lista topIndicesWexp è nulla 
                    // e non posso usarla, devo controllare questa situazione
                    if (topIndicesWexp.Any())
                    {

                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesWexp.Count < 3)
                        {
                            // Duplicate the last available one
                            topIndicesWexp.Add(topIndicesWexp[topIndicesWexp.Count - 1]);
                        }



                        // Convert to an array
                        top3Wexp = topIndicesWexp.Take(3).ToArray();


                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3Wexp[i] >= 0 && top3Wexp[i] < Wexpcounter.Length)
                            {
                                pervTop3Wexp[i] = Math.Round((Double)(Wexpcounter[top3Wexp[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3Wexp[i] = 0.0;
                            }

                        }


                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3Wexp[i] = -1;
                            pervTop3Wexp[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 Wexp con i valori più alti sono: " + string.Join(", ", top3Wexp));



                    rnd = new Random();

                    var topIndicesWinf = Winfcounter
                        .Select((value, idx) => new { Value = value, Index = idx })
                        .Where(x => x.Value > 0)  // Consider only values greater than zero
                        .OrderByDescending(x => x.Value)
                        .ThenBy(x => rnd.Next()) // Break ties randomly
                        .Select(x => x.Index)
                        .ToList(); // Convert to a list to facilitate duplication

                    if (topIndicesWinf.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesWinf.Count < 3 && topIndicesWinf.Count > 0)
                        {
                            // Duplicate the last available one
                            topIndicesWinf.Add(topIndicesWinf[topIndicesWinf.Count - 1]);
                        }


                        // Convert to an array
                        top3Winf = topIndicesWinf.Take(3).ToArray();


                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3Winf[i] >= 0 && top3Winf[i] < Winfcounter.Length)
                            {
                                pervTop3Winf[i] = Math.Round((Double)(Winfcounter[top3Winf[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3Winf[i] = 0.0;
                            }

                        }
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3Winf[i] = -1;
                            pervTop3Winf[i] = 0.0;
                        }
                    }

                    Console.WriteLine("I 3 Winf con i valori più alti sono: " + string.Join(", ", top3Winf));




                    rnd = new Random();
                    var topIndicesWSumExpInf = WSumExpInfcounter
                         .Select((value, idx) => new { Value = value, Index = idx })
                         .Where(x => x.Value > 0)  // Consider only values greater than zero
                         .OrderByDescending(x => x.Value)
                         .ThenBy(x => rnd.Next()) // Break ties randomly
                         .Select(x => x.Index)
                         .ToList(); // Convert to a list to facilitate duplication

                    if (topIndicesWSumExpInf.Any())
                    {
                        // If there are fewer than 3 elements, fill by duplicating the existing ones
                        while (topIndicesWSumExpInf.Count < 3)
                        {
                            topIndicesWSumExpInf.Add(topIndicesWSumExpInf[topIndicesWSumExpInf.Count - 1]); // Duplica l'ultimo disponibile
                        }



                        // Convert to an array
                        top3WSumExpInf = topIndicesWSumExpInf.Take(3).ToArray();

                        for (int i = 0; i < 3; i++)
                        {
                            if (evnEncodeCounter != 0 && top3WSumExpInf[i] >= 0 && top3WSumExpInf[i] < WSumExpInfcounter.Length)
                            {
                                pervTop3WSumExpInf[i] = Math.Round((Double)(WSumExpInfcounter[top3WSumExpInf[i]]) / evnEncodeCounter, 1);

                            }
                            else
                            {
                                pervTop3WSumExpInf[i] = 0.0;
                            }

                        }
                    }
                    else
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            top3WSumExpInf[i] = -1;
                            pervTop3WSumExpInf[i] = 0.0;
                        }
                    }
                    Console.WriteLine("I 3 SumWexpInf con i valori più alti sono: " + string.Join(", ", top3WSumExpInf));

                    // Generate the text string for the CCRT to be shown in the interface
                    // Save the Conflictual Core in a visible text field
                    var resourceManager = new System.Resources.ResourceManager("CCRT_MNG.Properties.Strings", typeof(CCRT_MNG.Properties.Strings).Assembly);

                    //MARCY da togliere, usato solo per stampe
                    /*var englishCulture = new CultureInfo("en");

                    ConflictualCore = string.Format(resourceManager.GetString("ConflictualCore", englishCulture),
                       resourceManager.GetString("W" + top3WSumExpInf[0] , englishCulture),
                       resourceManager.GetString("RO" + top3RO[0], englishCulture),
                       resourceManager.GetString("RS" + top3RS[0], englishCulture));*/
                    //// originale di seguito

                    ConflictualCore = string.Format(Strings.ConflictualCore,
                        resourceManager.GetString("W" + top3WSumExpInf[0]),
                        resourceManager.GetString("RO" + top3RO[0]),
                        resourceManager.GetString("RS" + top3RS[0]));
                    
                        ///fine originale


                    // FILE WRITING <yyyymmdd_hhmm>_main_out_<EncoderCode><id>_sum.csv
                    SavingMainOutTOCsvFile(_RapFileName, CodifierInitials, strCODnumber, evnCounterReal, evnEncodeCounter, evnAvgScore,
                                             top3RS, RScounter, pervTop3RS, top3RO, ROcounter, pervTop3RO,
                                          top3Wexp, Wexpcounter, pervTop3Wexp, top3Winf, Winfcounter, pervTop3Winf,
                                         top3WSumExpInf, WSumExpInfcounter, pervTop3WSumExpInf);

                    // string strCODtime = "1";

                    SavingRawDataTOCsvFile(_RapFileName, CodifierInitials, strCODnumber, strCODtime, RapSum, evnCounterReal);

                }
            }
            catch (Exception err)
            {
                MessageBoxResult error;

                error = MessageBox.Show("Error: " + err.Message, "Confirmation", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
        }

    }
}