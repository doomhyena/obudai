using System.Globalization;
using System.IO;

namespace _1_felev_05_het
{
    internal class Program
    {
        public static void Feladat(int n)
        {
            Console.WriteLine($"{n}.feladat: ");
        }
        static void Main(string[] args)
        {
            /// ELMÉLET BEMUTATÁSA ///

            /*
             
            Directory.CreateDirectory(@"C:\ MyFolder \ MyFirstFolder ");
            Directory.CreateDirectory("C:\\ MyFolder \\ MySecondFolder ");
            string[] allFolders = Directory.GetDirectories(@"C:\ MyFolder ");
            // { "C:\\ MyFolder \\ MyFirstFolder ", "C:\\ MyFolder \\ MySecondFolder " }
            string folderToDelete = "C:\\ MyFolder ";
            if (Directory.Exists(folderToDelete))
            {
                Directory.Delete(folderToDelete, true);
            }

            string original = @"C:\ SourceFolder \ mySource .txt";
            string copy = @"C:\ TargetFolder \ myTarget .txt";
            File.Copy(original, copy);
            if (File.Exists(original))
            {
                File.Delete(original);
            }
            File.Move(copy, original);

            string fileName = " heisenberg .txt";
            string text = "You clearly ’dont know who ’youre talking to , so let me clue you in.\nI am not in danger , Skyler.\nI am the danger .";
            string[] lines = { "A guy opens his door and gets shot , and you think that of me?", "No!", "I am the one who knocks !" };
            File.WriteAllText(fileName, text, System.Text.Encoding.ASCII);
            File.AppendAllLines(fileName, lines);
            string quoteAsText = File.ReadAllText(fileName);
            // "You clearly ’dont know who ’youre talking to , so let me clue you in.\n...\ nI am the one who knocks !\n"
            string[] quoteAsArray = File.ReadAllLines(fileName);
            // { "You clearly ’dont know who ’youre talking to , so let me clue you in.", ... "I am the one who knocks!" }

            StreamWriter myWriter = new StreamWriter(" elcamino .txt", true);
            myWriter.WriteLine("- What kind of pizza do you like , Jesse?");
            myWriter.WriteLine("- Pepperoni .");
            myWriter.Write("- Pepperoni , sure , classic . ");
            myWriter.WriteLine("I like that too.");
            myWriter.Close();

            StreamReader myReader = new StreamReader(" elcamino .txt", System.Text.Encoding.ASCII);
            while (!myReader.EndOfStream)
            {
                string oneLine = myReader.ReadLine();
                Console.WriteLine(oneLine);
            }
            myReader.Close();

            byte oneByte = 1;
            bool oneBoolean = false;
            char oneChar = 'A';
            double oneDouble = 1.0;
            FileStream writerStream = new FileStream(" somedata .bin", FileMode.Create);
            BinaryWriter myWriter = new BinaryWriter(writerStream);
            myWriter.Write(oneByte);
            myWriter.Write(oneBoolean);
            myWriter.Write(oneChar);
            myWriter.Write(oneDouble);
            myWriter.Close();
            writerStream.Close();
            FileStream readerStream = new FileStream(" somedata .bin", FileMode.Open);
            BinaryReader myReader = new BinaryReader(readerStream);
            bool oneBooleanRead = myReader.ReadBoolean(); // true
            double oneDoubleRead = myReader.ReadDouble(); // 8.2212523467983425E -320
            byte oneByteRead = myReader.ReadByte(); // 240
            char oneCharRead = myReader.ReadChar(); // '?'
            myReader.Close();
            readerStream.Close();
             
             */

            /// FELADATOK ///

            Feladat(1);

            string[] sorok = File.ReadAllLines(@"colorem_ipsum.txt");

            foreach (string item in sorok)
            {
                string[] darab = item.Split("#");

                Console.ForegroundColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), darab[0]);
                Console.WriteLine(darab[1]);
            }

            Feladat(2);

            DateTime datum = DateTime.Now;
            string valasz = "";

            do
            {
                List<int> nums = new List<int>();
                int huzasok = 0;
                Random rnd = new Random();

                while (huzasok < 5)
                {
                    int szam = rnd.Next(1, 91);

                    if (!nums.Contains(szam))
                    {
                        nums.Add(szam);
                        huzasok++;
                    }
                }

                string kiSzoveg = $"On {datum.ToString("yyyy. MM. dd.")} numbers were: {nums[0]} {nums[1]} {nums[2]} {nums[3]} {nums[4]}";

                Console.WriteLine(kiSzoveg);
                File.AppendAllText(@"huzott.txt", kiSzoveg + '\n');
                Console.Write("Another week? [y/n] ");
                valasz = Console.ReadLine();

                datum = datum.AddDays(7);

            } while (valasz.ToUpper() == "Y");

            Feladat(4);
            string[] beolvasottSorok = File.ReadAllLines(@"NHANES_1999-2018.csv");
            int[] SEQN = new int[beolvasottSorok.Length - 1];
            string[] SURVEY = new string[beolvasottSorok.Length - 1];
            double[] RIAGENDR = new double[beolvasottSorok.Length - 1];
            double[] RIDAGEYR = new double[beolvasottSorok.Length - 1];
            double[] BMXBMI = new double[beolvasottSorok.Length - 1];
            double[] LBDGLUSI = new double[beolvasottSorok.Length - 1];

            for (int i = 1; i < beolvasottSorok.Length; i++)
            {
                string[] eredmeny = beolvasottSorok[i].Split(',');

                SEQN[i - 1] = int.Parse(eredmeny[0]);
                SURVEY[i - 1] = eredmeny[1];
                RIAGENDR[i - 1] = double.Parse(eredmeny[2], CultureInfo.InvariantCulture);
                RIDAGEYR[i - 1] = double.Parse(eredmeny[3], CultureInfo.InvariantCulture);
                BMXBMI[i - 1] = double.Parse(eredmeny[4], CultureInfo.InvariantCulture);
                LBDGLUSI[i - 1] = double.Parse(eredmeny[5], CultureInfo.InvariantCulture);

            }

            string felmeres = "1999-2000";
            int numFFI = 0;
            double sumFFI = 0;
            int numNOI = 0;
            double sumNOI = 0;

            for (int i = 0; i < BMXBMI.Length; i++)
            {
                if (SURVEY[i] == felmeres && RIAGENDR[i] == 1)
                {
                    numFFI++;
                    sumFFI += BMXBMI[i];
                }

                if (SURVEY[i] == felmeres && RIAGENDR[i] == 2)
                {
                    numNOI++;
                    sumNOI += BMXBMI[i];
                }
            }

            double avgFFI = 0.0;
            double avgNOI = 0.0;

            if (numFFI != 0) avgFFI = sumFFI / numFFI;
            if (numNOI != 0) avgNOI = sumNOI / numNOI;


            Console.WriteLine($"A {felmeres} időszakban a férfiak átlagos BMI-je: {avgFFI}, a hölgyek átlagos BMI-je: {avgNOI}.");
            
            int numOssz = 0;
            int numVC = 0;

            for (int i = 0; i < LBDGLUSI.Length; i++)
            {
                if (SURVEY[i] == felmeres)
                {
                    numOssz++;
                    if (LBDGLUSI[i] > 5.6) numVC++;
                }
            }

            Console.WriteLine($"A {felmeres} időszakban 5.6-nál magasabb vércukorszint százaléka: {(double)numVC / numOssz * 100} %.");

            double maxBMI = BMXBMI[0];
            double maxBMIVc = LBDGLUSI[0];

            for (int i = 1; i < BMXBMI.Length; i++)
            {
                if (BMXBMI[i] > maxBMI)
                {
                    maxBMI = BMXBMI[i];
                    maxBMIVc = LBDGLUSI[i];
                }
            }

            Console.WriteLine($"Egy max BMI-s ({maxBMI}) alany vércukorszintje: {maxBMIVc}.");

            double tulsulyosOsszKor = 0;
            int tulsulyosSzama = 0;

            for (int i = 0; i < BMXBMI.Length; i++)
            {
                if (BMXBMI[i] > 30.0)
                {
                    tulsulyosOsszKor += RIDAGEYR[i];
                    tulsulyosSzama++;
                }
            }

            Console.WriteLine($"A teljes adathalmazban a túlsúlyosak átlagéletkora: {tulsulyosOsszKor / tulsulyosSzama}.");
        }
    }
}
