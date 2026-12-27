// Dessine un rectangle vide avec des étoiles.
const int hauteur = 4;
const int largeur = 6;

for (int ligne = 0; ligne < hauteur; ligne++)
{
    for (int colonne = 0; colonne < largeur; colonne++)
    {
        bool estSurLeBord = ligne == 0 || ligne == hauteur - 1
            || colonne == 0 || colonne == largeur - 1;

        Console.Write(estSurLeBord ? "*" : " ");
    }

    Console.WriteLine();
}
