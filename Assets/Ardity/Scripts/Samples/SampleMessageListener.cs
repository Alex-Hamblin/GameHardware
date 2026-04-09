/**
 * Ardity (Serial Communication for Arduino + Unity)
 * Author: Daniel Wilches <dwilches@gmail.com>
 *
 * This work is released under the Creative Commons Attributions license.
 * https://creativecommons.org/licenses/by/2.0/
 */

using System;
using UnityEngine;
using System.Collections;

/**
 * When creating your message listeners you need to implement these two methods:
 *  - OnMessageArrived
 *  - OnConnectionEvent
 */
public class SampleMessageListener : MonoBehaviour
{
    private GameObject player;
   [SerializeField] private GameObject HitBox;

   private void Start()
   {
       HitBox.gameObject.SetActive(false);
   }

   // Invoked when a line of data is received from the serial device.
    void OnMessageArrived(string msg)
    {
        Debug.Log("Message arrived: " + msg);
        if (msg.Contains("Performed"))
        {
             msg = msg.Replace("Performed", "");
             msg = msg.Replace(" ", "");
        }
        Debug.Log(msg);
        switch (msg)
        {
            case "Light" :
                HitBox.gameObject.SetActive(true);
                HitBox.gameObject.GetComponent<Renderer>().material.color = Color.red;
                break;
            case "Medium" :
                HitBox.gameObject.SetActive(true);
                HitBox.gameObject.GetComponent<Renderer>().material.color = Color.green;
                break;
            case "Heavy" :
                HitBox.gameObject.SetActive(true);
                HitBox.gameObject.GetComponent<Renderer>().material.color = Color.blue;
                break;
            case "Special" :
                HitBox.gameObject.SetActive(true);
                HitBox.gameObject.GetComponent<Renderer>().material.color = Color.yellow;
                break;
            case "Input Failed":
                HitBox.gameObject.SetActive(false);
                break;
        }

        StartCoroutine(HideHitBox());
    }

    private IEnumerator HideHitBox()
    {
        yield return new WaitForSeconds(0.5f);
        HitBox.gameObject.SetActive(false);
    }
    // Invoked when a connect/disconnect event occurs. The parameter 'success'
    // will be 'true' upon connection, and 'false' upon disconnection or
    // failure to connect.
    void OnConnectionEvent(bool success)
    {
        if (success)
            Debug.Log("Connection established");
        else
            Debug.Log("Connection attempt failed or disconnection detected");
    }
}
