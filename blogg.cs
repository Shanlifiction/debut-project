using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Bloggen

{
internal class Program
	{
	static void Main(string[] args)
	{
		Console.WriteLine("\n\tHejsan! Välkommen till en bloggportal skapad av Shanli. " +
							"Var god välj ett alternativ nedan och klicka enter.");
		List<string[]> blogg = new List<string[]>(); //inhämtar data från användaren genom en stringvektorlista
		bool visaMeny = true; //återkommer till meny så länge användaren inte avslutar programmet
		while (visaMeny) //SÅLÄNGE "visaMeny = sant" så kommer applikationen att loopa
	{
		//Användaren välkomnas med följande menyval:
		Console.WriteLine("\t1) Skriv nytt inlägg i bloggen\n" +
							"\t2) Skriv ut alla blogginlägg\n" +
							"\t3) Sök inlägg i bloggen\n" +
							"\t4) Exit");
		int.TryParse(Console.ReadLine(), out int input); //konverterar ett värde till siffra utan att riskera programkrasch
		switch (input) //switch funktion i menyn
	{
			case 1: //case 1 skapar varje enskilt inlägg inom en stängvektor
					//samt sparar tiden för när inlägg skapas
			string[] inlägg = new string[3] { "", "", "" }; //stringvektor deklareras inom invändningsområde
			//ny vektor skapas varje gång användaren går in i caset
			Console.Clear();
			Console.WriteLine("\tNytt inlägg! ");
			Console.Write("\tSkriv en titel: ");
			inlägg[0] = Console.ReadLine();
			Console.WriteLine("Skriv ditt innehåll: ");
			inlägg[1] = Console.ReadLine();
			//Console.WriteLine("Dagens datum: ");
			inlägg[2] = DateTime.Now.ToString();
			Console.WriteLine("Ditt inlägg skapades: " + inlägg[2]);
			blogg.Add(inlägg); //titel+innehåll+tid (tre element) läggs till i bloggen/stringvektorn/stringvektorlistan
			break;

			case 2: //case 2 gör det möjligt att skriva ut alla skapade inlägg i bloggen
					//(utan Console.Clear för det upplevs tydligare för användarupplevelsen)
			int räknare = 1; //delar ut inläggens ordning/nummer
			bool remove = false;
			Console.WriteLine("Samtliga blogginlägg!");
			Console.WriteLine("---------------------------------------");
			if (blogg.Count() == 0)
			{
				Console.WriteLine("\tHär är det tomt!"); //ska presenteras när bloggen är tom
														//[PROBLEM: användaren når aldrig hit]
			}
				foreach (string[] skapatInlägg in blogg)
			{
				for (int g = 0; g < blogg.Count; g++)
			{
				DateTime skapad = DateTime.Now;
				TimeSpan inläggTid = skapad - DateTime.Parse(blogg[g][2]);
				int minuter = Convert.ToInt32(inläggTid.TotalMinutes);
				Console.WriteLine(blogg[g][0] + ". Inlägg nr: " + räknare
											+ ". Skapades: " + minuter + "min sedan."); //skriver ut befintliga inlägg, dess ordning
																						//och hur många minuter sedan inläggen skapades
									räknare++; //adderar 1 till räknaren (/varje nytt inlägg)
			}
				Console.WriteLine("\nÖnskar du ta bort ett inlägg klicka 0, annars klicka enter.");
				string inputt = Console.ReadLine(); //deklarerar och initierar sting-variabel för att möjliggöra
													//att användaren kan välja att ta bort inlägg genom att knappa 0
				if (inputt == "0")
			{
				remove = true;
			}
				else //annars går användaren vidare utan att ta bort något inlägg
			{
				Console.Clear();
				Console.WriteLine("Klicka enter för att få upp menyn igen.");
				break;
			}
		}
				if (remove) {
				blogg.RemoveAt(0); //ska ta bort inlägg
									//[PROBLEM: felmeddelande kring foreach-loopen uppstår,
									//oklart anledningen till att inlägget tas bort med fel från foreach:en]
				Console.WriteLine("Ditt inlägg är nu borttaget. Om du vill, får du gärna skriva ett nytt!");
	}
	break;

			case 3: //case 3 gör det möjligt att söka på ord
					//och möjligen hitta ett särskilt inlägg (genom titel)
			Console.Clear();
			Console.WriteLine("\tSök efter ett inlägg! " + "Skriv en fullständig bloggtitel: ");
			string keyword = Console.ReadLine();
			for (int i = 0; i < blogg.Count;i++) //linjär sökning i bloggportalens innehåll
			{
				if (blogg[i][0].ToLower() == keyword.ToLower()) //OM sökordet finns i bloggen (gör en JÄMFÖRELSE)
																//spelar ingen roll om sökningen sker i stora/små bokstäver
			{
				Console.WriteLine("\tSökningen gav resultat. Inlägget " + blogg[i][0] + " finns i bloggen!" +
									"\n\tInläggets innehåll: " + blogg[i][1]);
				break; //bryter efter hittat resultat anges //[PROBLEM: sökningen görs i samma ordning som inlägg skrivs
					//och skriver ut "hittas inte" tills den hittar sökordet.]
			}
				else //annars anges
			{
				int plussa = i + 1; //adderar 1 till i för att redogöra för vilket inlägg sökordet ej finns i
				Console.WriteLine("\tSökningen " + keyword + " kan inte hittas i bloggens inlägg " + plussa + "."); //ifall sökningen ej finns
			}
	}
	break;
			case 4:
			Console.Clear();
			visaMeny = false; //avslutar programmet
			Console.WriteLine("\tAvslutar programmet.");
			break;
			default: //felmeddelande och guidning
			Console.WriteLine("\tVar god skriv in ett av menyvalen. Klicka enter för att få upp menyn igen.");
			break;
	}
	Console.ReadLine(); //gör att konsolfönstret inte stängs ner direkt.
	}
}
}
}