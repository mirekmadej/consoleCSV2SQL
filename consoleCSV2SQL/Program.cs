namespace consoleCSV2SQL
{
    /// <summary>
    /// klasa CSV2SQL jes klasą.....
    /// </summary>
    class CSV2SQL
    {
        private int liczbaPol = 1;
        private string separator;
        private string fileName;
        private int[] dlugosciPol;
        private bool[] czyPolaNum;
        private List<string> linie = new List<string>();
        public static string sCreateTable {  get; private set; }
        public static List<string> sInserts {  get; private set; }
        /// <summary>
        /// konstruktor 
        /// </summary>
        /// <param name="fileName">nazwa pliku CSV</param>
        /// <param name="separator">separator pól w pliku CSV, domyslnie średnik</param>
        public CSV2SQL(string fileName, string separator = ";")
        {
            this.separator = separator;
            this.fileName = fileName;
            wczytajDane();
            var temp = linie[0].Split(this.separator);
            liczbaPol = temp.Length;
            dlugosciPol = new int[liczbaPol];
            for (int i = 0; i < liczbaPol; i++)
                dlugosciPol[i] = 0;
            czyPolaNum = new bool[liczbaPol];
            for (int i = 0; i < liczbaPol; i++)
                czyPolaNum[i] = true;

            znajdzDlugosciPol();
            znajdzTypyPol();
            queryCreateTable();

            linie.RemoveAt(0);
            foreach (string s in linie)
                queryInsert(s);

            //zwolnienie pamięci
            linie.Clear();
        }

        private void wczytajDane()
        {
            string linia;
            using (var r = File.OpenText(fileName))
            {
                while (r.Peek() > -1)
                {
                    linia = r.ReadLine();
                    linie.Add(linia);
                }
            }
        }

        private void znajdzDlugosciPol()
        {
            string[] dane;
            for (int i = 1; i < linie.Count; i++)
            {
                dane = linie[i].Split(separator);
                for (int j = 0; j < dane.Length; j++)
                    if (dane[j].Length > dlugosciPol[j])
                        dlugosciPol[j] = dane[j].Length;
            }
        }
        private void znajdzTypyPol()
        {
            double temp;
            string[] dane;
            for (int i = 1; i < linie.Count; i++)
            {
                dane = linie[i].Split(";");
                for (int j = 0; j < dane.Length; j++)
                    if (czyPolaNum[j])
                        czyPolaNum[j] = double.TryParse(dane[j], out temp);
            }
        }
        private void queryCreateTable()
        {
            var opis = linie[0];
            var dane = opis.Split(";");
            string query = "CREATE TABLE mytable( ";
            string typ = "VARCHAR";
            if (czyPolaNum[0])
                typ = "NUMERIC";
            query += $"{dane[0]} {typ}({dlugosciPol[0]}) NOT NULL PRIMARY KEY ";

            for (int i = 1; i < dane.Length; i++)
            {
                if (czyPolaNum[i])
                    typ = "NUMERIC";
                else
                    typ = "VARCHAR";

                query += $", {dane[i]} {typ}({dlugosciPol[i]}) ";
                // nie sprawdziliśmy czy pole nie jest null
            }

            query += ");";
            sCreateTable = query;
            /* przykład z innych danych
             * plik;odcień;nazwa;cena;info;reklama
            CREATE TABLE mytable(
             plik    VARCHAR(2) NOT NULL PRIMARY KEY
            ,odcień  VARCHAR(9) NOT NULL
            ,nazwa   VARCHAR(16) NOT NULL
            ,cena    NUMERIC(6) NOT NULL
            ,info    VARCHAR(22) NOT NULL
            ,reklama VARCHAR(8)
          );*/
        }



        private string queryInsert(string dane)
        {
            string query = "INSERT INTO mytable( ";


            return query;
            //INSERT INTO mytable(plik,odcień,nazwa,cena,info,reklama)
            //VALUES ('f1','fioletowy','No Risk No story','27,29','Oszczedzasz 33%',NULL);
            //f1;fioletowy;No Risk No story;27,29;Oszczedzasz 33%;
            //f2; fioletowy; Moony Whispers; 38,99; Mój wybór Kasia Kot; NOWOŚĆ
        }
    }
    internal class Program
    {
        
        static void Main(string[] args)
        {
            
            CSV2SQL csv2sql = new CSV2SQL("dane.csv");
            string sCreate = CSV2SQL.sCreateTable;
            Console.WriteLine(sCreate);

        }

        private static string queryInsert(string dane)
        {
            string query = "INSERT INTO mytable( ";


            return query;
            //INSERT INTO mytable(plik,odcień,nazwa,cena,info,reklama)
            //VALUES ('f1','fioletowy','No Risk No story','27,29','Oszczedzasz 33%',NULL);
            //f1;fioletowy;No Risk No story;27,29;Oszczedzasz 33%;
            //f2; fioletowy; Moony Whispers; 38,99; Mój wybór Kasia Kot; NOWOŚĆ
        }   

    }
}
