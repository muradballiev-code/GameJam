using System.Collections.Generic;
using UnityEngine;

public class SpawnPortal : MonoBehaviour
{
    /*
    public int num;

    public BoxCollider2D gridArea;
    public GameObject spawnPortalPref;

    // Start is called before the first frame update
    void Start()
    {
        num = Random.Range(1, 4);

        RandomPosition();
    }

    public void RandomPosition()
    {
        Bounds bounds = gridArea.bounds;
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float y = Random.Range(bounds.min.y, bounds.max.y);

        GameObject portal = Instantiate(spawnPortalPref);
        portal.transform.position = new Vector3(Mathf.Round(x), Mathf.Round(y), 0);

        portal.transform.SetParent(transform);
    }
    */

    /*
    private int _maxPortals = 4;
    protected int _currentPortals = 0;
    [SerializeField]
    protected GameObject _mainPoortal;

    protected GameObject[] _portals = new GameObject[4];

    [SerializeField]
    protected GameObject[] _rooms = new GameObject[4];

    protected Dictionary<string, bool> _portalActiveInfo = new Dictionary<string, bool>();
    private GameObject _targetRoom = null;
    private Bounds _bound;

    protected bool _isStart = true;

    void Update()
    {
        if (_isStart)
        {
            Debug.Log("Worrrk!!");
            AddPortal("One");
            //AddPortal("Square (1)");
            //AddPortal("Square (2)");
            //AddPortal("Square (3)");
            _isStart = false;
        }
    }

    public void AddPortal(string nameOfRoom)
    {
        Debug.Log("Work");

        if (_currentPortals < _maxPortals)
        {
            if (_mainPoortal == null)
                Debug.Log($"{gameObject.name}", gameObject);
            _portals[_currentPortals] = Instantiate(_mainPoortal, new Vector2(0, 0), Quaternion.identity);
            
            FindNameOfRoom(nameOfRoom);

            if (_targetRoom != null && _targetRoom.transform.childCount == 0)
            {
                Transform portal = _portals[_currentPortals].transform;

                Vector3 worldScale = portal.lossyScale;

                portal.SetParent(_targetRoom.transform, true);

                // восстанавливаем масштаб
                Vector3 parentScale = _targetRoom.transform.lossyScale;

                portal.localScale = new Vector3(
                    worldScale.x / parentScale.x,
                    worldScale.y / parentScale.y,
                    worldScale.z / parentScale.z
                );
                Debug.Log("Found GameObject");
                Debug.Log("Found GameObject");
            }
            else
            {
                Debug.Log("Problem of Non-definded room or maybe room  already comprises childs");
                return;
            }

            _bound = _targetRoom.GetComponent<BoxCollider2D>().bounds;
            
            if (_bound != null)
            {
                float x = Random.Range(_bound.min.x + 0.2f, _bound.max.x - 0.2f);
                float y = Random.Range(_bound.min.y + 0.2f, _bound.max.y - 0.2f);
                _portals[_currentPortals].transform.position = new Vector3(x, y, 0);
            }
            else
            {
                Debug.Log("not found Collider");
                return;
            }

            _portalActiveInfo[_portals[_currentPortals].name] = true;
            _currentPortals ++;
            Debug.Log("Ended Succesfully!");
        }
    }

    public string ManageActivatePortal(string nameOfPortal, bool isActivate)
    {
        if (_portalActiveInfo[nameOfPortal] == isActivate)
        {
            Debug.Log($"{nameOfPortal} has already {isActivate}!");
            return $"{nameOfPortal} has already {isActivate}!";
        }

        int indexOfRoom;
        FindIndexOfPortal(nameOfPortal, out indexOfRoom);

        if (indexOfRoom == -1)
        {
            Debug.Log("UnFound Name");
            return "UnFound Name";
        }

        _portals[indexOfRoom].SetActive(isActivate);
        Debug.Log($"{nameOfPortal} active turned to {isActivate}!");
        return $"{nameOfPortal} active turned to {isActivate}!";
    }

    private void FindNameOfRoom(string nameOfroom)
    {
        bool isFound = false;
        foreach (var room in _rooms)
        {
            if (nameOfroom == room.tag)
            {
                _targetRoom = room;
                isFound = true;
            }
        }

        if (!isFound)
        {
            _targetRoom = null;
            Debug.Log("Notqwork");
        }
    }
    private string FindIndexOfPortal(string nameOfPortal, out int indexOfRoom)
    {
        int index = -1;
        bool isFound = false;
        for (int i = 0; i < _currentPortals; i++)
        {
            if (_portals[i].tag == nameOfPortal)
            {
                index = i;
                isFound = true;
                break;

            }
        }

        if (isFound)
        {
            indexOfRoom = index;
        }
        else
        {
            indexOfRoom = index;
        }

        return "MethodCompleted";


    }
        
        */
}

//public class PortalManager : SpawnPortal
//{

//}

