using UnityEngine;
using UnityEngine.Events;
using Yarn.Unity;

public class DialogueCounter : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private string[] dialogueNodes;
    [SerializeField] private int incrementsPerDialogue = 2;

    public UnityEvent onAllDialoguesComplete;
    public UnityEvent onDialogueStart;
    public UnityEvent onDialogueComplete;

    private int count;
    private int dialogueIndex;
    private bool lastDialogueStarted;
    private bool finished;

    private void Start()
    {
        dialogueRunner.onDialogueComplete.AddListener(OnDialogueComplete);
        //dialogueRunner.onDialogueStart.AddListener(OnDialogueStart);
    }

    private void OnDestroy()
    {
        if (dialogueRunner != null) 
        {
            
        }
        dialogueRunner.onDialogueComplete.RemoveListener(OnDialogueComplete);
        //dialogueRunner.onDialogueStart.RemoveListener(OnDialogueStart);
    }

    public void OnDialogueStart()
    {

    }

    private void OnDialogueComplete()
    {
        onDialogueComplete.Invoke();
        if (lastDialogueStarted && !finished)
        {
            finished = true;
            onAllDialoguesComplete.Invoke();
        }
    }

    public void Increment()
    {
        count++;

        if (count >= incrementsPerDialogue)
        {
            count = 0;
            PlayNextDialogue();
        }
    }

    private void PlayNextDialogue()
    {
        onDialogueStart.Invoke();

        if (dialogueIndex >= dialogueNodes.Length)
        { 
            return; 
        }

        dialogueRunner.StartDialogue(dialogueNodes[dialogueIndex]);
        dialogueIndex++;

        if (dialogueIndex >= dialogueNodes.Length) 
        {
            lastDialogueStarted = true;
        }
    }
}
