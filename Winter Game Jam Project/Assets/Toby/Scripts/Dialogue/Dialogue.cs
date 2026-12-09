using UnityEngine;
using System.Linq;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Dialogue", menuName = "Scriptable Objects/Dialogue")]
public class Dialogue : ScriptableObject
{
        public bool hasEvent;
    [System.Serializable]
    public struct DialoguePiece
    {
        [TextArea(3, 10)]
        public string sentence;

        public string name;
        public Sprite icon;
        public int textSize;
    }
    public List<DialoguePiece> dialogueConversation;
}
