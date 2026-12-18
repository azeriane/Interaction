
using UnityEngine;
using TMPro;

public class AppFlowManager : MonoBehaviour
{
    public static AppFlowManager Instance { get; private set; }

    [Header("PANELS")]
    [SerializeField] private GameObject homePanel;
    [SerializeField] private GameObject participantPanel;
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private GameObject techniquePanel;
    [SerializeField] private GameObject assemblyPanel;
    [SerializeField] private GameObject resultsPanel;

    [Header("PARTICIPANT")]
    [SerializeField] private TMP_InputField participantInputField;
    [SerializeField] private TMP_Text participantTitleText;
    [SerializeField] private TMP_Text participantInfoText;

    [Header("RESULTS")]
    [SerializeField] private TMP_Text resultStatusText;
    [SerializeField] private TMP_Text resultDetailsText;

    private string participantId = "";
    private string selectedTechnique = "";
    private bool assemblySucceeded = false;

    public string ParticipantId => participantId;
    public string SelectedTechnique => selectedTechnique;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("Un autre AppFlowManager existe déjà !");
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ShowOnly(homePanel);
    }

    // Afficher un seul écran à la fois
    private void ShowOnly(GameObject targetPanel)
    {
        GameObject[] panels =
        {
            homePanel,
            participantPanel,
            instructionsPanel,
            techniquePanel,
            assemblyPanel,
            resultsPanel
        };

        foreach (GameObject panel in panels)
        {
            if (panel != null)
                panel.SetActive(panel == targetPanel);
        }

        if (targetPanel == null)
            Debug.LogError("Le panneau demandé n'est pas assigné !");
    }

    // ÉCRAN 1 : Accueil
    public void ShowParticipantPanel()
    {
        ShowOnly(participantPanel);

        if (participantTitleText != null)
            participantTitleText.text = "IDENTIFICATION DU PARTICIPANT";
    }

    // ÉCRAN 2 : Identification
    public void ContinueToInstructions()
    {
        if (participantInputField == null)
        {
            Debug.LogError("ParticipantInputField non assigné !");
            return;
        }

        string enteredId = participantInputField.text.Trim();

        if (string.IsNullOrWhiteSpace(enteredId))
        {
            if (participantTitleText != null)
                participantTitleText.text =
                    "Veuillez saisir votre identifiant !";

            Debug.LogWarning("Identifiant vide !");
            return;
        }

        participantId = enteredId;

        if (participantTitleText != null)
            participantTitleText.text = "IDENTIFICATION DU PARTICIPANT";

        Debug.Log("Participant : " + participantId);

        ShowOnly(instructionsPanel);
    }

    // ÉCRAN 3 : Instructions
    public void ShowTechniquePanel()
    {
        ShowOnly(techniquePanel);
    }

    // ÉCRAN 4 : Sélection Direct Grab
    public void SelectDirectGrab()
    {
        StartAssembly("Direct Grab");
    }

    // ÉCRAN 4 : Sélection Ray-Based
    public void SelectRayBased()
    {
        StartAssembly("Ray-Based Interaction");
    }

    // ÉCRAN 5 : Démarrage de l'assemblage
    private void StartAssembly(string technique)
    {
        if (string.IsNullOrEmpty(participantId))
        {
            Debug.LogError("Aucun participant identifié !");
            ShowOnly(participantPanel);
            return;
        }

        selectedTechnique = technique;
        assemblySucceeded = false;

        if (participantInfoText != null)
        {
            participantInfoText.text =
                "Participant : " + participantId +
                "\nTechnique : " + selectedTechnique;
        }

        Debug.Log("Début de l'expérience : " + selectedTechnique);

        ShowOnly(assemblyPanel);
    }

    // Appelée par le futur système de validation
    // lorsque l'assemblage est correct.
    public void MarkAssemblySuccess()
    {
        assemblySucceeded = true;
        DisplayResults();
    }

    // Bouton TERMINER
    public void FinishExperiment()
    {
        DisplayResults();
    }

    // ÉCRAN 6 : Résultats
    private void DisplayResults()
    {
        if (resultStatusText != null)
        {
            resultStatusText.text = assemblySucceeded
                ? "ASSEMBLAGE RÉUSSI"
                : "ASSEMBLAGE ÉCHOUÉ";

            resultStatusText.color = assemblySucceeded
                ? Color.green
                : Color.red;
        }

        if (resultDetailsText != null)
        {
            resultDetailsText.text =
                "PARTICIPANT : " + participantId +
                "\nTECHNIQUE : " + selectedTechnique +
                "\n\nLes mesures expérimentales seront ajoutées ici.";
        }

        Debug.Log(
            "Résultat : " +
            (assemblySucceeded ? "Réussi" : "Échoué")
        );

        ShowOnly(resultsPanel);
    }

    // Retour à l'accueil
    public void ReturnToHome()
    {
        participantId = "";
        selectedTechnique = "";
        assemblySucceeded = false;

        if (participantInputField != null)
            participantInputField.text = "";

        ShowOnly(homePanel);
    }
}
