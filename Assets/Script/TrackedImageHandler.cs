using UnityEngine;
using UnityEngine.XR.ARFoundation;
public class TrackedImageHandler : MonoBehaviour
{
    [SerializeField] GameObject _trackedImagePrefab;
    [SerializeField] float offset = 0.5f;
    public void OnTrackedImageChange(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var trackable in args.added)
        {
            GameObject go = Instantiate(_trackedImagePrefab, trackable.gameObject.transform, true);
            go.transform.localPosition = new Vector3(0, offset, 0);
            
        }

        foreach (var trackable in args.updated)
        {
            
        }

        foreach (var trackable in args.removed)
        {
            
        }
    }
   // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
