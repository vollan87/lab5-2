using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class FollowerNPCScript : MonoBehaviour, IInteractable   
{
    [SerializeField] Key requiredKey;               

    [TextArea]
    [SerializeField] string description;            
    [TextArea]
    [SerializeField] string messageStart;           
    [TextArea]
    [SerializeField] string messageEnd;             
    [TextArea]
    [SerializeField] string messageLose;            

    [SerializeField] float catchDistance = 1.5f;    
    [SerializeField] float safeTime = 3f;           

    [SerializeField] DialoguePanelScript dialogue;  

    public UnityEvent onComplete;                   

    NavMeshAgent agent;
    PlayerScript target;                            

    bool talked = false;                            
    bool following = false;                         
    bool finished = false;                          
    bool gameOver = false;                          

    float timer;                                    

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!following) return;

        if (target.inventory.hasKey(requiredKey))   
        {
            following = false;
            finished = true;
            agent.ResetPath();
            onComplete?.Invoke();
            return;
        }

        agent.SetDestination(target.transform.position);    

        if (timer > 0)                                      
        {
            timer -= Time.deltaTime;
            return;
        }

        if (Vector3.Distance(transform.position, target.transform.position) < catchDistance)    
            loseGame();
    }

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)       
    {
        if (gameOver) return;
        if (following) return;                      

        dialogue.getButton().onClick.RemoveAllListeners();

        if (!talked)                                
        {
            dialogue.setText(messageStart);
            dialogue.getButton().onClick.AddListener(() => onStartDialogueEnd(player));
        }
        else                                        
        {
            dialogue.setText(messageEnd);
            dialogue.getButton().onClick.AddListener(() => dialogue.gameObject.SetActive(false));
        }

        dialogue.gameObject.SetActive(true);
    }

    public void onStartDialogueEnd(PlayerScript player) 
    {
        talked = true;
        following = true;
        target = player;
        timer = safeTime;
        dialogue.gameObject.SetActive(false);
    }

    void loseGame()                                     
    {
        gameOver = true;
        following = false;
        Time.timeScale = 0;                             

        dialogue.setText(messageLose);
        dialogue.getButton().onClick.RemoveAllListeners();
        dialogue.getButton().onClick.AddListener(restart);
        dialogue.gameObject.SetActive(true);
    }

    void restart()                                      
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTriggerExit(Collider other)          
    {
        if (other.CompareTag("Player") && !gameOver)
            dialogue.gameObject.SetActive(false);
    }
}