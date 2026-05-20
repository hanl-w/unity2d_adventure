using UnityEngine;
using UnityEngine.UIElements;
using System;

public class UIHandler : MonoBehaviour
{
   	public static UIHandler instance { get; private set; }

   	public float displayTime = 4.0f;
   	private VisualElement m_NonPlayerDialogue;
   	private float m_TimerDisplay;

   	private VisualElement m_Healthbar;

   	private VisualElement m_WinScreen;
   	private VisualElement m_LoseScreen; 
	private Label m_enemycounter;
	int enemiesfixed=0;

  
   	private void Awake()
   	{
       	instance = this;
   	}

   	void Start()
   	{
       	UIDocument uiDocument = GetComponent<UIDocument>();
       	m_Healthbar = uiDocument.rootVisualElement.Q<VisualElement>("healthbar");
       	SetHealthValue(1.0f);

       	m_NonPlayerDialogue = uiDocument.rootVisualElement.Q<VisualElement>("NPCdialogue");
       	m_NonPlayerDialogue.style.display = DisplayStyle.None;
       	m_TimerDisplay = -1.0f;

       	m_LoseScreen = uiDocument.rootVisualElement.Q<VisualElement>("losescreencontainer");
       	m_WinScreen = uiDocument.rootVisualElement.Q<VisualElement>("winscreencontainer");    
		m_enemycounter = uiDocument.rootVisualElement.Q<Label>("counterlabel");

		foreach (enemycontroller enemy in FindObjectsOfType<enemycontroller>())
		{
			enemy.onFixed += EnemyFixed;
		}
		SetEnemyCounter(FindObjectsOfType<enemycontroller>().Length);

   	}


   	public void SetHealthValue(float percentage)
   	{
       	m_Healthbar.style.width = Length.Percent(100 * percentage);
   	}

   	private void Update()
   	{
       	if (m_TimerDisplay > 0)
       	{
           		m_TimerDisplay -= Time.deltaTime;
				player player = FindObjectOfType<player>();
           		if (m_TimerDisplay < 0||player.MoveAction.ReadValue<Vector2>()!=Vector2.zero)
           		{
               		m_NonPlayerDialogue.style.display = DisplayStyle.None;
           		}
       	}
   	}

   	public void DisplayDialogue()
   	{
       	m_NonPlayerDialogue.style.display = DisplayStyle.Flex;
       	m_TimerDisplay = displayTime;
   	}

   	public void DisplayWinScreen() 
   	{
       	m_WinScreen.style.opacity = 1.0f;
   	}

   	public void DisplayLoseScreen() 
   	{
       	m_LoseScreen.style.opacity = 1.0f;
   	}
	public void SetEnemyCounter(int enemycount)
	{
		m_enemycounter.text="剩余敌人: "+enemycount;
	}
	public void EnemyFixed()
	{
		enemiesfixed++;
		SetEnemyCounter(FindObjectsOfType<enemycontroller>().Length-enemiesfixed);
	}
}
