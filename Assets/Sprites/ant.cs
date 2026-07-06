using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using System.Collections.Generic;
using System.Collections;

public class ant : MonoBehaviour {
    public LayerMask targetLayer;
    public float visionDistance;
    public float rotFreedom;
    // 0 = searching, 1 = returning
    public int status;
    public GameObject foodMarker;
    public GameObject homeMarker;
    public LayerMask foodMarkerLayer;
    public LayerMask homeMarkerLayer;
    public LayerMask foodLayer;
    public LayerMask homeLayer;
    private Rigidbody2D rb;
    private float radToDeg;
    private float degToRad;
    private float nextSpawnTime = 0f;


    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();
        radToDeg = 180 / Mathf.PI;
        degToRad = Mathf.PI / 180;
    }

    // Update is called once per frame
    void Update() {
        float newRot = Random.Range(-rotFreedom, rotFreedom);
        int num = 0;
        bool done = false;
        for (int i = 0; i < 180; i += 10) {
            if (done) {
                break;
            }
            Vector2 dir = visionDistance * new Vector2(Mathf.Cos((i + rb.rotation) * degToRad), Mathf.Sin((i + rb.rotation) * degToRad));
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, dir, visionDistance, targetLayer);
            foreach (RaycastHit2D hit in hits) {
                // Debug.DrawRay(transform.position, dir, Color.green);
                if (hit.collider is null) {
                    continue;
                }
                // Relative Position
                Vector2 relPos = hit.transform.position - transform.position;
                // Debug.Log("Ant sees: " + hit.collider.name);
                if ((status == 0 && hit.collider.gameObject.layer == 9) || (status == 1 && hit.collider.gameObject.layer == 11)) {
                    newRot = i - 90;
                    num = 1;
                    done = true;
                    break;
                }
                if (hit.distance < 0.2) {
                    continue;
                }
                // Debug.Log("Ant sees: " + hit.collider.gameObject.layer);
                if ((status == 0 && hit.collider.gameObject.layer == 8) || (status == 1 && hit.collider.gameObject.layer == 10)) {
                    Debug.Log("Detected: " + status.ToString());
                    newRot += i - 90;
                    num++;
                }
                Debug.DrawRay(transform.position, dir, Color.green);
            }
        }
        if (num != 0) {
            rb.rotation += newRot/num;
        } else {
            rb.rotation += newRot;
        }
        Vector2 move = new Vector2(-Mathf.Sin(rb.rotation * degToRad), Mathf.Cos(rb.rotation * degToRad));
        Debug.DrawRay(transform.position, move, Color.red);
        rb.velocity = move;
        if (Time.time > nextSpawnTime) {
            if (status == 0) {
                GameObject newMarker = Instantiate(homeMarker, transform.position, Quaternion.identity);
            } else if (status == 1) {
                GameObject newMarker = Instantiate(foodMarker, transform.position, Quaternion.identity);
            }
            nextSpawnTime += 0.5f;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) {
        // Debug.Log("HIT!");
        if (collision.gameObject.layer == 9) {
            status = 1;
        } else if (collision.gameObject.layer == 11) {
            status = 0;
        } else if (collision.gameObject.layer == 7) {
            rb.rotation += 180;
            rb.velocity *= -1;
        }
    }
}
