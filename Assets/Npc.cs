using UnityEngine;
using static System.TimeZoneInfo;
using UnityEngine.Localization;
using TMPro;

public class Npc : MonoBehaviour
{
    GameObject dialoguePanel;

    public bool setDialogue;
    bool inDialogue;

    //Camera
    public float transitionTime = 0.5f;
    public Collider2D newCameraBounds,npcCameraBounds;
    private bool isTransitioning = false;
    CameraFollow camFollow;
    public float newFieldOfView;

    //Dialogue UI
    public GameObject globe;
    public LocalizedString dialogue;
    public TMP_Text dialogueText;
    public string id;


    public float typingSpeed = 0.03f;

    bool isTyping;
    string currentText;
    int dialogueNumber;

    Coroutine typingCoroutine;

    [Header("Configuración del diálogo")]
    public int dialogueStart = 1;
    public int dialogueEnd = 5;
    public bool canCloseDialogue = false;

    public Animator anim;

    private void Update()
    {
        if (inDialogue && Input.GetKeyDown(KeyCode.E))
        {
            if (dialoguePanel == null || !dialoguePanel.activeSelf)
            {
                OpenDialogue();
            }
            else
            {
                NextDialogue();
            }
        }
    }

    void OpenDialogue()
    {
        if (!setDialogue)
        {
            setDialogue = true;

            GameObject canvasBoss = GameObject.FindGameObjectWithTag("Canvas");
            dialoguePanel = canvasBoss.transform.Find("DialoguePanel").gameObject;

            dialogueText = dialoguePanel.GetComponentInChildren<TMP_Text>();

            dialogueNumber = dialogueStart;
            id = "N" + dialogueNumber.ToString("D3");
        }

        dialoguePanel.SetActive(true);
        globe.SetActive(false);

        ChangeDialogue(id);
    }

    void NextDialogue()
    {
        if (!setDialogue)
        {
            setDialogue = true;

            GameObject canvas = GameObject.FindGameObjectWithTag("Canvas");
            dialoguePanel = canvas.transform.Find("DialoguePanel").gameObject;
            dialogueText = dialoguePanel.GetComponentInChildren<TMP_Text>();

            dialogueNumber = int.Parse(id.Substring(1));
        }

        if (!dialoguePanel.activeSelf)
        {
            dialoguePanel.SetActive(true);
        }

        globe.SetActive(false);

        // Si todavía se está escribiendo, mostrar todo
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentText;
            isTyping = false;
            return;
        }

        if (dialogueNumber >= dialogueEnd)
        {
            if (canCloseDialogue)
            {
                CloseDialogue();
            }

            return;
        }

        dialogueNumber++;
        id = "N" + dialogueNumber.ToString("D3");

        ChangeDialogue(id);
    }

    public void ChangeDialogue(string id)
    {
        Debug.Log("Change Dialogue" + id);
        anim.Play(id);
        dialogue.TableReference = "Nikki";
        dialogue.TableEntryReference = id;

        dialogue.StringChanged -= UpdateText;
        dialogue.StringChanged += UpdateText;

        dialogue.RefreshString();
    }

    void UpdateText(string value)
    {
        currentText = value;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeText());
    }

    System.Collections.IEnumerator TypeText()
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in currentText)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            if(camFollow == null)
            {
                camFollow = Camera.main.GetComponent<CameraFollow>();               
            }

            camFollow.NewFieldOfView(newFieldOfView);

            if (camFollow != null && npcCameraBounds != null)
            {
                StartCoroutine(ChangeBoundsSmooth(camFollow, npcCameraBounds));
            }
            inDialogue = true;
            globe.SetActive(true);
        }            
    }

    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
            if (camFollow != null && newCameraBounds != null)
            {
                camFollow.ResetFieldOfView();
                StartCoroutine(ChangeBoundsSmooth(camFollow, newCameraBounds));
            }
            inDialogue = false;
            globe.SetActive(false);
        }
    }

    void CloseDialogue()
    {
        dialoguePanel.SetActive(false);
        inDialogue = false;
        globe.SetActive(false);
    }

    private System.Collections.IEnumerator ChangeBoundsSmooth(CameraFollow camFollow, Collider2D targetBounds)
    {
        isTransitioning = true;

        // Guardamos los bounds actuales
        Collider2D oldBounds = camFollow.cameraBounds;
        camFollow.cameraBounds = targetBounds;

        // Si quieres interpolar entre bounds (opcional)
        float elapsed = 0f;
        while (elapsed < transitionTime)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        isTransitioning = false;
    }

}
