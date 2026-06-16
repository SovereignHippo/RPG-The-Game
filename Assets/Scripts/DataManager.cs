using UnityEngine;

public class DataManager : MonoBehaviour
{

    public static DataManager instance;

    public static Attributes attributes = new Attributes();
    public static KeyCodes keyCodes = new KeyCodes();
    public static Colors colors = new Colors();
    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    public class Attributes 
    {
        public int isAGirl = 1;
    }

    public class KeyCodes 
    {
        public KeyCode ButtonA = KeyCode.E;
        public KeyCode ButtonAAlt = KeyCode.E;
        public KeyCode ButtonB = KeyCode.R;
        public KeyCode ButtonBAlt = KeyCode.R;
        public KeyCode ButtonRight = KeyCode.D;
        public KeyCode ButtonRightAlt = KeyCode.D;
        public KeyCode ButtonLeft = KeyCode.A;
        public KeyCode ButtonLeftAlt = KeyCode.A;
        public KeyCode ButtonDown = KeyCode.S;
        public KeyCode ButtonDownAlt = KeyCode.S;
        public KeyCode ButtonUp = KeyCode.W;
        public KeyCode ButtonUpAlt = KeyCode.W;
    }

    public class Colors
    {
        public TextColors textColors = new TextColors();
        public class TextColors 
        {
            public Color Base = Color.black;
            public Color HighlightMain = Color.blue;
            public Color HighlightSecoundary = Color.magenta;
        }

    }


    

    
}
