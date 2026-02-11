using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class DialogueUI : MonoBehaviour
{
    public TMP_Text dialogueText;
    public TMP_Text nameText;
    public Button nextButton;

    public Transform optionsContainer;     
    public GameObject optionButtonPrefab; 
    private DialogueManager manager;
    public GameObject dialogueBox;
    public GameObject dialogueBoxImage;
    public GameObject dialogueBoxImageExpand;
    public Image dialogueImage;
    public Image dialogueImageExpand;

    [Header("Typewriter")]
    public float charDelay = 0.03f;
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string fullText = "";

    private void Awake()
    {
        if (nextButton != null)
            nextButton.onClick.AddListener(OnNextClicked);
    }

    public void BindManager(DialogueManager dialogueManager)
    {
        manager = dialogueManager;
    }

    public void UpdateDialogue(DialogueEntry data)
    {
        if(data.text == null || data.speaker == null) return;
        if (nameText != null)
            nameText.text = data.speaker;

        if (data.options != null && data.options.Count > 0)
        {
            StopTypewriter();

            foreach (Transform child in optionsContainer)
                Destroy(child.gameObject);

            foreach (var option in data.options)
            {
                GameObject optionButtonObj = Instantiate(optionButtonPrefab, optionsContainer);
                TMP_Text optionText = optionButtonObj.GetComponentInChildren<TMP_Text>();
                if (optionText != null)
                    optionText.text = option.text;

                Button optionButton = optionButtonObj.GetComponent<Button>();
                if (optionButton != null)
                {
                    optionButton.onClick.AddListener(() =>
                    {
                        if (option.next != null && option.next != "")
                        {
                            TextAsset jsonFile = Resources.Load<TextAsset>(option.next);
                            DialogueData newData = JsonUtility.FromJson<DialogueData>(jsonFile.text);
                            manager.StartDialogue(newData);
                        }
                        else if (option.quest != null && option.quest != "")
                        {
                            manager?.EndDialogue();
                            GameManager.SaveFileData();
                            GameManager.LoadQuestData(option.quest);
                        }
                        else
                        {
                            manager?.EndDialogue();
                        }
                    });
                }
            }

            if (nextButton != null)
                nextButton.gameObject.SetActive(false);

            LayoutRebuilder.ForceRebuildLayoutImmediate(optionsContainer as RectTransform);
        }
        else
        {
            foreach (Transform child in optionsContainer)
                Destroy(child.gameObject);

            if (nextButton != null)
                nextButton.gameObject.SetActive(true);
        }

        if (data.image != null && data.image != "")
        {
            Sprite imgSprite = Resources.Load<Sprite>(data.image);
            if (imgSprite != null)
            {
                dialogueImage.sprite = imgSprite;
                dialogueImageExpand.sprite = imgSprite;
                dialogueBoxImage.SetActive(true);
            }
            else
            {
                dialogueBoxImage.SetActive(false);
            }
        }
        else
        {
            dialogueBoxImage.SetActive(false);
        }

        StartTypewriter(data.text);
    }

    void StartTypewriter(string text)
    {
        fullText = text;
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in fullText)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(charDelay);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    void StopTypewriter()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        dialogueText.text = fullText;
        isTyping = false;
        typingCoroutine = null;
    }

    private void OnNextClicked()
    {
        if (isTyping)
        {
            StopTypewriter();
            return;
        }
        manager?.NextLine();
    }

    public void toggleExpandImage(bool expand)
    {
        if (expand)
        {
            dialogueBoxImageExpand.SetActive(true);
            dialogueBoxImage.SetActive(false);
            dialogueBox.SetActive(false);
        }
        else
        {
            dialogueBoxImageExpand.SetActive(false);
            dialogueBoxImage.SetActive(true);
            dialogueBox.SetActive(true);
        }
    }
}
