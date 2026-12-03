# STRIKORA — développement et compilation à distance depuis iPhone

## Architecture

- Le dépôt GitHub est la source du projet Unity.
- GitHub Actions exécute les contrôles et les builds sur des runners cloud.
- L'iPhone sert à modifier les fichiers, déclencher les workflows et récupérer les artefacts.
- Vercel peut héberger une page web de présentation/téléchargement, mais ne compile pas le projet Unity.

## Workflows disponibles

### STRIKORA cloud preflight
Déclenché à chaque push touchant Unity ou les workflows, ou manuellement.
Il vérifie la structure du projet, le manifeste Unity, la version de l'éditeur et l'entrée de build.
Il signale si le secret UNITY_LICENSE est absent. Il ne compile pas le jeu.

### STRIKORA native build
Déclenchement manuel, choix Android APK/AAB, Windows, Linux, macOS ou iOS.
Il utilise Unity 6000.0.65f1 et game-ci/unity-builder.
Il exige un secret de dépôt nommé UNITY_LICENSE contenant une licence Unity valide au format accepté par GameCI.
L'absence de ce secret fait échouer l'étape de compilation.

## Configuration depuis Safari sur iPhone

1. Ouvrir le dépôt GitHub : https://github.com/markellosmarcel-bot/Strikora-
2. Ouvrir Settings du dépôt.
3. Ouvrir Secrets and variables, puis Actions.
4. Ajouter un nouveau repository secret nommé exactement UNITY_LICENSE.
5. Coller la valeur de licence obtenue par la procédure officielle Unity/GameCI. Ne jamais la publier dans un fichier, une issue, un commit ou une conversation.
6. Ouvrir Actions.
7. Exécuter d'abord STRIKORA cloud preflight.
8. Lorsque le secret est configuré et que le contrôle passe, exécuter STRIKORA native build et choisir Android APK pour un premier essai.

## Limites actuelles

- Aucun build natif n'est déclaré réussi tant qu'un run GitHub Actions n'est pas terminé avec succès et qu'un artefact n'est pas disponible.
- Unity Hub n'est pas disponible sur iPhone. La licence doit être obtenue par une méthode officielle compatible avec l'activation cloud/headless de Unity.
- Les modèles humains Humanoid, leurs animations, les équipes configurées et les tests sur appareils restent nécessaires avant une version commerciale.
- Le préflight statique ne compile pas le C# et ne prouve pas que le jeu fonctionne.
- iOS nécessite une chaîne de build/signature Apple et des profils de provisioning valides pour distribuer une application installable.
- Les secrets ne doivent jamais être envoyés dans le chat.

## Références

- Unity ID : https://id.unity.com/
- Unity licensing: https://docs.unity.com/
- GameCI Unity Builder: https://game.ci/docs/github/builder/
