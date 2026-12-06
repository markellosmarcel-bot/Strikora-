# STRIKORA — compilation cloud depuis iPhone

## Voie recommandée : Unity Build Automation (UBA)

Le dépôt GitHub contient déjà le projet Unity sous le dossier `Unity/`. Unity Build Automation peut récupérer ce dépôt Git et compiler les cibles prises en charge dans le cloud. Cette voie évite d'installer Unity Editor ou Unity Hub sur l'iPhone et évite d'utiliser le workflow GitHub Actions GameCI qui, lui, attend un fichier de licence Unity.

Documentation officielle :
- https://docs.unity.com/en-us/build-automation
- https://docs.unity.com/en-us/build-automation/get-started-with-build-automation/connect-your-version-control-system
- https://docs.unity.com/en-us/build-automation/basic-build-configuration/overview
- https://activation.unity3d.com/products/pricing-updates

## Configuration initiale à faire dans le navigateur iPhone

1. Ouvrir https://cloud.unity.com et se connecter avec le même compte Unity que celui créé pour STRIKORA.
2. Ouvrir **Development → Build Automation**. Si demandé, activer Unity DevOps / Build Automation pour l'organisation personnelle.
3. Dans **Source control**, choisir **GitHub**, autoriser l'accès au dépôt `markellosmarcel-bot/Strikora-` et sélectionner ce dépôt.
   - Pour un dépôt public, l'accès minimal documenté est `public_repo` avec un token classique.
   - Pour un token fine-grained, accorder `Contents: Read-only`; si l'auto-build est activé, ajouter `Webhooks: Read and write`.
   - Ne jamais envoyer le token dans une conversation. Le saisir uniquement dans l'interface officielle Unity.
4. Créer une configuration de build Android :
   - Repository : `markellosmarcel-bot/Strikora-`
   - Branch : branche par défaut du dépôt
   - Project subfolder path : `Unity`
   - Unity version : activer **Auto detect** (le projet contient `ProjectSettings/ProjectVersion.txt`)
   - Platform : Android
   - Auto-build : désactivé au premier essai, pour éviter de consommer les minutes sans contrôle.
5. Enregistrer, puis lancer un premier build manuel depuis **Build History**.
6. À la fin, ouvrir le résultat et télécharger l'artefact Android proposé par Unity. Un APK installable peut nécessiter les paramètres de sortie/signature adaptés ; une AAB est destinée notamment à Google Play.

## Quotas et coûts à surveiller

La page tarifaire Unity indique pour le niveau gratuit Unity DevOps des allocations mensuelles de 200 minutes Windows Micro, 100 minutes Mac Standard et 100 minutes Linux Micro, plus 25 GB de stockage et 100 GB de transfert sortant. Les minutes dépendent du type de machine et de la plateforme ; surveiller **Administration → Cost and Usage**. Les dépassements peuvent bloquer le service et nécessiter l'ajout d'un moyen de paiement. Ne pas activer de facturation pay-as-you-go sans accord explicite.

Les builds iOS nécessitent des certificats/profils de signature Apple pour produire une application distribuable. Un build iOS cloud ne dispense pas du compte et de la signature Apple requis pour la distribution.

## Limites actuelles du projet

- La configuration cloud ne crée pas les modèles humains 3D manquants et ne valide pas les animations.
- Les scènes de fondation doivent être générées par l'outil Editor du projet avant de pouvoir tester le gameplay complet. Le pipeline de build doit exécuter la génération de scènes avant la compilation.
- Une compilation réussie ne prouve pas que le jeu est jouable sans défaut : il faudra ensuite tester les scènes, commandes tactiles, règles, performances et appareils réels.
- Les paiements Premium, le multijoueur en ligne et les services backend ne sont pas encore une intégration de production complète.
- Le workflow GitHub Actions `.github/workflows/strikora-native-build.yml` reste une solution secondaire ; il nécessite les secrets Unity `UNITY_LICENSE`, `UNITY_EMAIL` et `UNITY_PASSWORD`. Ne pas y coller de secrets dans les fichiers du dépôt.

## Résultat attendu

La première étape concrète est de connecter le dépôt dans Unity Build Automation et de lancer un build Android de diagnostic. Si le tableau de bord refuse le dépôt ou si la configuration n'affiche pas le dossier `Unity`, arrêter avant toute facturation et relever le message exact.
