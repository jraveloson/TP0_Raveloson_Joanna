using System;
using System.Threading;

class Program
{
    // La suite du commencement ...
    static string GetNomComplet(string nom, string prenom)
    {
        return prenom.ToLower() + " " + nom.ToUpper();
    }

    static float CalculeIMC(float poids, int taille)
    {
        float tailleEnMetres = taille / 100.0f;
        float imc = 0;
        imc = poids / (tailleEnMetres * tailleEnMetres);
        return imc;
    }

    // La continuité de la suite du début…
    static void CommentaireIMC(float imc)
    {
        const string ANOREXIE = "Attention à l’anorexie !";
        const string MAIGRICHON = "Vous êtes un peu maigrichon !";
        const string NORMAL = "Vous êtes de corpulence normale !";
        const string SURPOIDS = "Vous êtes en surpoids !";
        const string OBESITE_MODEREE = "Obésité modérée !";
        const string OBESITE_SEVERE = "Obésité sévère !";
        const string OBESITE_MORBIDE = "Obésité morbide !";
        if (imc < 16.5)
        {
            Console.WriteLine(ANOREXIE);
        }
        else if (imc >= 16.5 && imc < 18.5)
        {
            Console.WriteLine(MAIGRICHON);
        }
        else if (imc >= 18.5 && imc < 25)
        {
            Console.WriteLine(NORMAL);
        }
        else if (imc >= 25 && imc < 30)
        {
            Console.WriteLine(SURPOIDS);
        }
        else if (imc >= 30 && imc < 35)
        {
            Console.WriteLine(OBESITE_MODEREE);
        }
        else if (imc >= 35 && imc < 40)
        {
            Console.WriteLine(OBESITE_SEVERE);
        }
        else if (imc >= 40)
        {
            Console.WriteLine(OBESITE_MORBIDE);
        }
    }

    static void CheveuxSurLaTete()
    {
        while(true)
        {
            Console.WriteLine("Combien de cheveux avez-vous sur la tête ?");
            string essai = Console.ReadLine();
            int nbCheveux = 0;
            if(int.TryParse(essai, out nbCheveux))
            {
                if(nbCheveux < 100000 || nbCheveux > 150000)
                {
                    Console.WriteLine("Erreur : le nombre doit être compris entre 100000 et 150000.");
                }
                else
                {
                    Console.WriteLine("OK");
                    break;
                }
            }
            else
            {
                Console.WriteLine("Entrée invalide. Veuillez entrer un nombre entier.");
            }
        }
    }

    static void Main(string[] args)
    {
        int choix = 0;
        do
        {
            //Au commencement ...
            string nom = string.Empty;
            string prenom = string.Empty;
            int taille = 0;
            float poids = 0.0f;
            int age = 0;
            float imc = 0.0f;
            string nomComplet = string.Empty;
            Console.WriteLine("Bienvenue sur mon programme, jeune étranger imberbe");
            
            // Vérification nom prénom
            while(true)
            {
                Console.WriteLine("Donne moi ton nom, vil chenapan :  :");
                nom = Console.ReadLine();
                Console.WriteLine("Et quel est ton prénom, petit galopin :");
                prenom = Console.ReadLine();
                if (int.TryParse(nom, out _) || nom.Any(char.IsDigit) || int.TryParse(prenom, out _) || prenom.Any(char.IsDigit))
                {
                    Console.WriteLine("Merci de ne pas entrer de chiffres dans le nom ou le prénom.");
                }
                else
                {
                    nomComplet = GetNomComplet(nom, prenom);
                    Console.WriteLine("Bonjour " + nomComplet + " !");
                    break;
                }
            }

            // Vérification taille et poids
            while(true)
            {
                string saisieTaille = string.Empty;
                string saisiePoids = string.Empty;
                Console.WriteLine("Quelle est ta taille, en cm ?");
                saisieTaille = Console.ReadLine();
                Console.WriteLine("Et ton poids, en kg ?");
                saisiePoids = Console.ReadLine();
                if (int.TryParse(saisieTaille, out taille) && taille > 0 && float.TryParse(saisiePoids, out poids) && poids > 0)
                {
                    imc = CalculeIMC(poids, taille);
                    Console.WriteLine("Ton IMC est de " + imc.ToString("0.0"));
                    CommentaireIMC(imc);
                    break;
                }
                else
                {
                    Console.WriteLine("Merci d'entrer une taille valide en cm et un poids valide en kg.");
                }
            }
            
            // Vérification âge
            while(true)
            {
                Console.WriteLine("Quel âge as-tu, petit scarabée ?");
                string saisieAge = Console.ReadLine();
                if(int.TryParse(saisieAge, out age) && age > 0)
                {
                    if (age < 18)
                    {
                        Console.WriteLine("Tu es un morveux puéril et immature qui n’a même pas le droit d’acheter de l’alcool en grande surface !");
                    }
                    else
                    {
                        Console.WriteLine("Tu es majeur, tu peux entrer dans le bar.");
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("Merci d'entrer un âge valide.");
                }
            }

            CheveuxSurLaTete();

            // Pour aller plus loin que la continuation de la suite de l’enchaînement de la prolongation de la continuité du début…
            Console.WriteLine("Choisis entre : 1- Quitter le programme, 2- Recommencer le programme, 3- Compter jusqu'à 10, 4- Téléphoner à tata Jacqueline");
            choix = int.Parse(Console.ReadLine());
            switch(choix)
            {
                case 1:
                    Console.WriteLine("Au revoir !");
                    Thread.Sleep(3000); // pause de 3 secondes
                    return;
                case 2:
                    break;
                case 3:
                    for(int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine(i);
                        Thread.Sleep(1000); 
                    }
                    Console.WriteLine("Au revoir !");
                    Thread.Sleep(3000);
                    return;
                case 4:
                    Console.WriteLine("Appel en cours... Votre appel a été transféré vers la messagerie de tata Jacqueline. Laisser un message après LES bips de son frère.");
                    Console.WriteLine("Fonctionne mieux avec des écouteurs.");
                    Console.Beep(262, 400); // Do
                    Console.Beep(294, 400); // Ré
                    Console.Beep(330, 400); // Mi
                    Console.Beep(262, 400); // Do
                    Console.Beep(262, 400); // Do
                    Console.Beep(294, 400); // Ré
                    Console.Beep(330, 400); // Mi
                    Console.Beep(262, 400); // Do

                    Console.Beep(330, 400); // Mi
                    Console.Beep(349, 400); // Fa
                    Console.Beep(392, 800); // Sol
                    Console.Beep(330, 400); // Mi
                    Console.Beep(349, 400); // Fa
                    Console.Beep(392, 800); // Sol

                    Console.Beep(392, 200); // Sol
                    Console.Beep(440, 200); // La
                    Console.Beep(392, 200); // Sol
                    Console.Beep(349, 200); // Fa
                    Console.Beep(330, 400); // Mi
                    Console.Beep(262, 400); // Do
                    Console.Beep(392, 200); // Sol
                    Console.Beep(440, 200); // La
                    Console.Beep(392, 200); // Sol
                    Console.Beep(349, 200); // Fa
                    Console.Beep(330, 400); // Mi
                    Console.Beep(262, 400); // Do

                    Console.Beep(262, 400); // Do
                    Console.Beep(392, 400); // Sol
                    Console.Beep(262, 800); // Do
                    Console.Beep(262, 400); // Do
                    Console.Beep(392, 400); // Sol
                    Console.Beep(262, 800); // Do

                    Thread.Sleep(3000);
                    
                    return;
                default:
                    Console.WriteLine("Choix invalide.");
                    break;
            }
        }
        while(choix == 2);
    }
}




