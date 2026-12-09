using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Linq;
public class DialogueManager : MonoBehaviour, IDataPersistence
{
    [SerializeField] private TMPro.TMP_Text dialogueText;

    [SerializeField] public Animator dialogueBoxAnimator;

    [SerializeField] private GameObject dialogueBox;

    [SerializeField] private Image icon;

    [SerializeField] private TMPro.TMP_Text nameText;

    [SerializeField] public float textSpeed;

    [SerializeField] public Dialogue conversation;

    [SerializeField] private int index;

    [SerializeField] private List<AudioClip> NPCVoices;

    [SerializeField] private AudioSource NPCAudio;

    [SerializeField] public bool inTrigger;

    [SerializeField] public UnityEvent dialogueEvent;

    [SerializeField] public bool isOpen;

    [SerializeField] public bool isVoiceActed;

    [SerializeField] public bool usedEvent;

    [SerializeField] public GameObject mouth;

    [SerializeField] private DialogueManager[] dialogueManagers;

    [SerializeField] private bool forced;

    [SerializeField] private bool intro;

    [SerializeField] private bool introCheck2;
    void Start()
    {
        //dialogueManagers = FindObjectsByType<DialogueManager>();
    }

    // Update is called once per frame
    void Update()
    {
        //dialogueManagers = FindObjectsByType<DialogueManager>();
        if (!forced)
        {
            if (inTrigger)
            {
                if (Input.GetMouseButtonDown(2))
                {
                    if (dialogueBox.activeSelf == false)
                    { 
                        StartDialogue();
                    }
                    else if (dialogueBox.activeSelf == true && dialogueText.text == conversation.dialogueConversation[index].sentence)
                    {
                        NextLine();
                    }
                    else if (dialogueBox.activeSelf == true && dialogueText.text != conversation.dialogueConversation[index].sentence)
                    {
                        StopAllCoroutines();
                        dialogueText.text = conversation.dialogueConversation[index].sentence;
                    }
                }
            }
            if (inTrigger == false && isOpen == true)
            {
                mouth.SetActive(false);
                StopAllCoroutines();
                index = 0;
                NPCAudio.Stop();
                dialogueBoxAnimator.SetBool("Active", false);
                StartCoroutine(TurnOff());
                isOpen = false;
            } 
            foreach (var dia in dialogueManagers)
            {
                if (dia.inTrigger == true)
                {
                    if (dialogueBox.activeSelf == false)
                    {
                        mouth.SetActive(true);
                    }
                    else
                    {
                        mouth.SetActive(false);
                    }
                    break;
                }
                else
                {
                    mouth.SetActive(false);
                }
            }
        }
        if (forced)
        {
            if (Input.GetMouseButtonDown(2))
            {
                if (dialogueBox.activeSelf == true && dialogueText.text == conversation.dialogueConversation[index].sentence)
                {
                    NextLine();
                }
                else if (dialogueBox.activeSelf == true && dialogueText.text != conversation.dialogueConversation[index].sentence)
                {
                    StopAllCoroutines();
                    dialogueText.text = conversation.dialogueConversation[index].sentence;
                }
            }
        }
    }

    public void StartDialogue()
    {
        isOpen = true;
        index = 0;
        dialogueText.text = "";
        dialogueBox.SetActive(true);
        dialogueBoxAnimator.SetBool("Active", true);
        nameText.text = conversation.dialogueConversation[index].name;
        icon.sprite = conversation.dialogueConversation[index].icon;
        nameText.fontSize = conversation.dialogueConversation[index].textSize;
        StartCoroutine(TypeLine());
    }

    IEnumerator TurnOff()
    {
        yield return new WaitForSeconds(0.5f);
        mouth.SetActive(false);
        index = 0;
        dialogueText.text = "";
        dialogueBox.SetActive(false);
        if (conversation.hasEvent)
        {
            if (usedEvent == false)
            {
                dialogueEvent.Invoke();
                usedEvent = true;
            }
        }
        NPCAudio.Stop();
    }
    IEnumerator TypeLine()
    {
        int letterCount = 0;
        if (isVoiceActed && NPCAudio.isPlaying == false)
        {
            NPCAudio.clip = NPCVoices[0];
            NPCAudio.Play();
            Statics.Move(NPCVoices, NPCVoices.IndexOf(NPCVoices[0]), NPCVoices.IndexOf(NPCVoices.Last()));
        }
        foreach (char c in conversation.dialogueConversation[index].sentence.ToCharArray())
        {
            dialogueText.text += c;
            letterCount += 1;
            if (letterCount % 2 != 0)
            {
                PlaySound();
            }
            yield return new WaitForSeconds(textSpeed);
        }
    }
    public void PlaySound()
    {
        if (!isVoiceActed)
        {
            NPCAudio.clip = NPCVoices[0];
            NPCAudio.Play();
            NPCVoices = (List<AudioClip>)NPCVoices.Shuffle();
        }
    }
    public void NextLine()
    {
        if (index < conversation.dialogueConversation.Count - 1)
        {
            if (isVoiceActed == true)
            {
                NPCAudio.Stop();
            }
            index++;
            dialogueText.text = string.Empty;
            nameText.text = conversation.dialogueConversation[index].name;
            icon.sprite = conversation.dialogueConversation[index].icon;
            nameText.fontSize = conversation.dialogueConversation[index].textSize;
            StartCoroutine(TypeLine());
        }
        else
        {
            dialogueBoxAnimator.SetBool("Active", false);
            NPCAudio.Stop();
            StartCoroutine(TurnOff());
        }
    }
    public void ChangeDialoguePiece(Dialogue newConversation)
    {
        conversation = newConversation;
    }

    public void TurnOffIntro()
    {
        intro = false;
        //player.enabled = true;
    }
    public void LoadData(GameData data)
    {
        if (intro == true)
        {
            intro = data.intro;
        }
    }

    public void SaveData(ref GameData data)
    {
        data.intro = intro;
    }
}
