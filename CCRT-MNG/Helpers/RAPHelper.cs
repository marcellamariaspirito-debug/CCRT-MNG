using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;

namespace CCRT_MNG.Helpers
{   
    
    public class RapHelper
    {
        /// <summary>
        /// Represents a RAP event, including category frequencies,
        /// a unique identifier, and a calculated event score.
        /// </summary>
        public class RapEvent
        {
            /// <summary>
            /// An array containing the frequencies of the Expressed Wish (Wexp) category.
            /// </summary>    
            public int[] Wexp = new int[8];
            /// <summary>
            /// An array containing the frequencies of the Inferred Wish (Winf) category.
            /// </summary>
            public int[] Winf = new int[8];
            /// <summary>
            /// An array containing the frequencies of the Representation of the Other (RO) category.
            /// </summary>
            public int[] Ro = new int[8];
            /// <summary>
            /// An array containing the frequencies of the Representation of the Self (RS) category.
            /// </summary>
            public int[] Rs = new int[8];

            /// <summary>
            /// The unique event identifier.
            /// </summary>
            public int Nv = 0;

            /// <summary>
            /// The overall score assigned to the event.
            /// </summary>
            public Double EvnScore = 0;
        }

        /// <summary>
        /// Represents a phrase to be coded within the RAP framework,
        /// including its associated event number and categorical values.
        /// </summary>
        public class RapPhrase    {
            /// <summary>
            /// The identifier of the RAP event to which this phrase belongs.
            /// </summary>
            public int eventNum;

            /// <summary>
            /// The actual phrase to be analyzed and coded.
            /// </summary>
            public string phrase;

            /// <summary>
            /// An array containing two values for the Representation of the Other (RO) category.
            /// </summary>
            public int[] RO = new int[2];

            /// <summary>
            /// An array containing two values for the Representation of the Self (RS) category.
            /// </summary>
            public int[] RS = new int[2];

            /// <summary>
            /// An array containing two values for the Expressed Wish (Wexp) category.
            /// </summary>
            public int[] Wexp = new int[2];

            /// <summary>
            /// An array containing two values for the Inferred Wish (Winf) category.
            /// </summary>
            public int[] Winf = new int[2];


        }

     
        readonly static public string[] searchlist = { "RS", "RO", " W ", " (W) ", "EVN"};

     
    }

    
      
        

        /*public static bool IsBluetoothEnable()
        {

            SelectQuery sq = new SelectQuery("SELECT DeviceId FROM Win32_PnPEntity WHERE service='BthLEEnum'");
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(sq);
            return searcher.Get().Count > 0;
        }*/
        //funzioni per salvare i dati

}