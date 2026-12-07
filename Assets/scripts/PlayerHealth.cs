/*
 * GameObject: Player (or the GameObject with the 2D Collider & Rigidbody2D)
 * Required Dependencies: 
 * - UnityEngine.UI.Scrollbar (assigned in the Inspector)
 * - AudioSource (on this GameObject or assigned in the Inspector)
 * - AudioClip for death audio (assigned in the Inspector)
 * - Collider2D & Rigidbody2D (on this GameObject)
 * - Enemy GameObjects tagged as "Enemy" with a Collider2D
 * Description: Controls player health, updates a UI Scrollbar to visually represent remaining health, handles 2D collision damage from objects tagged "Enemy", plays a death audio clip when health reaches zero, and waits 2.5 seconds before reloading the current scene.
 * Current Version: 1.1
 * VERSION 1.0: Initial implementation of 2D collision damage (7 damage on "Enemy" tag), UI Scrollbar health visualization starting at 100 health, and scene reset upon depletion.
 * VERSION 1.1: Added death AudioClip playback and a 2.5-second delay before reloading the scene upon death.
 */

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    // Requires a float representing the starting and maximum health (set to 100).
    [SerializeField] private float maxHealth = 100f;

    // Requires a float representing the fixed damage taken per collision (set to 7).
    [SerializeField] private float damageAmount = 7f;

    // Requires the exact tag string assigned to enemy GameObjects (set to "Enemy").
    [SerializeField] private string enemyTag = "Enemy";

    [Header("UI Reference")]
    // Requires a reference to the UI Scrollbar component used as the health bar.
    [SerializeField] private Scrollbar healthScrollbar;

    [Header("Death Settings")]
    // Requires an AudioSource component used to play the death sound effect.
    [SerializeField] private AudioSource audioSource;

    // Requires an AudioClip asset that plays when the player's health reaches zero.
    [SerializeField] private AudioClip deathClip;

    // Requires a float representing the delay in seconds before reloading the scene (set to 2.5).
    [SerializeField] private float respawnDelay = 2.5f;

    // Tracks the player's current health during gameplay.
    private float currentHealth;

    // Prevents the death sequence from triggering multiple times during the respawn delay.
    private bool isDead = false;

    private void Start()
    {
        InitializeHealth();
    }

    // Sets current health to maxHealth and updates the UI Scrollbar at the start of the game.
    private void InitializeHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        UpdateHealthBar();
    }

    // Unity 2D physics callback triggered when this object's Collider2D makes contact with another Collider2D.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(enemyTag))
        {
            TakeDamage(damageAmount);
        }
    }

    // Subtracts damage from currentHealth, clamps it so it never drops below zero, updates the UI, and checks for death.
    private void TakeDamage(float amount)
    {
        if (isDead)
        {
            return;
        }

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthBar();

        if (currentHealth <= 0f)
        {
            HandleDeath();
        }
    }

    // Updates the Scrollbar's size property (0.0 to 1.0) to reflect the percentage of remaining health.
    private void UpdateHealthBar()
    {
        if (healthScrollbar != null)
        {
            healthScrollbar.size = currentHealth / maxHealth;
        }
    }

    // Marks the player as dead, plays the death audio clip, and starts the delayed scene reset coroutine.
    private void HandleDeath()
    {
        isDead = true;
        PlayDeathAudio();
        StartCoroutine(ResetGameAfterDelay());
    }

    // Plays the assigned death AudioClip through the AudioSource if both are assigned.
    private void PlayDeathAudio()
    {
        if (audioSource != null && deathClip != null)
        {
            audioSource.PlayOneShot(deathClip);
        }
    }

    // Waits for the specified respawnDelay in seconds before reloading the current scene.
    private IEnumerator ResetGameAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        ResetGame();
    }

    // Reloads the currently active scene to reset the game.
    private void ResetGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}