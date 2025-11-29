import { Injectable, OnDestroy } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AudioService implements OnDestroy {
  private isPlaying = false;
  private beepInterval: any;
  private timeoutId: any;
  private audioContext: AudioContext | null = null;

  constructor() {
    // Initialize Web Audio API context
    this.initAudioContext();
  }

  private initAudioContext(): void {
    try {
      this.audioContext = new (window.AudioContext || (window as any).webkitAudioContext)();
    } catch (error) {
      console.warn('Web Audio API not supported, falling back to system beep');
    }
  }

  /**
   * Start continuous buzzer sound for new order alert
   * Buzzes for 5 minutes continuously until stopped
   */
  startNewOrderAlert(): void {
    if (this.isPlaying) {
      console.log('🔔 Buzzer already playing');
      return; // Already playing
    }

    this.isPlaying = true;
    console.log('🔔 Starting new order alert buzzer');

    // Initialize audio context if needed
    this.initAudioContext();

    // Play immediate beep to test
    this.playBeep();

    // Start continuous beeping (every 1 second)
    this.beepInterval = setInterval(() => {
      this.playBeep();
    }, 1000);

    // Auto-stop after 5 minutes (300 seconds)
    this.timeoutId = setTimeout(() => {
      console.log('⏰ Auto-stopping buzzer after 5 minutes');
      this.stopNewOrderAlert();
    }, 5 * 60 * 1000);
  }

  /**
   * Stop the buzzer sound immediately
   */
  stopNewOrderAlert(): void {
    if (!this.isPlaying) {
      return;
    }

    this.isPlaying = false;
    console.log('🔇 Stopping new order alert buzzer');

    // Clear interval and timeout
    if (this.beepInterval) {
      clearInterval(this.beepInterval);
      this.beepInterval = null;
    }

    if (this.timeoutId) {
      clearTimeout(this.timeoutId);
      this.timeoutId = null;
    }
  }

  /**
   * Play a single beep sound
   */
  private playBeep(): void {
    if (this.audioContext) {
      this.playWebAudioBeep();
    } else {
      this.playSystemBeep();
    }
  }

  /**
   * Play beep using Web Audio API (more reliable and customizable)
   */
  private playWebAudioBeep(): void {
    if (!this.audioContext) return;

    try {
      // Resume audio context if suspended (required by some browsers)
      if (this.audioContext.state === 'suspended') {
        this.audioContext.resume();
      }

      // Create oscillator for beep sound
      const oscillator = this.audioContext.createOscillator();
      const gainNode = this.audioContext.createGain();

      // Connect nodes
      oscillator.connect(gainNode);
      gainNode.connect(this.audioContext.destination);

      // Configure beep sound (higher frequency for attention-grabbing)
      oscillator.frequency.setValueAtTime(1000, this.audioContext.currentTime); // 1000 Hz
      oscillator.type = 'sine';

      // Configure volume and fade
      gainNode.gain.setValueAtTime(0.3, this.audioContext.currentTime);
      gainNode.gain.exponentialRampToValueAtTime(0.01, this.audioContext.currentTime + 0.3);

      // Play for 300ms
      oscillator.start(this.audioContext.currentTime);
      oscillator.stop(this.audioContext.currentTime + 0.3);

    } catch (error) {
      console.warn('Web Audio beep failed, falling back to system beep:', error);
      this.playSystemBeep();
    }
  }

  /**
   * Fallback to browser system beep with multiple methods
   */
  private playSystemBeep(): void {
    console.log('🔊 Attempting system beep...');

    // Method 1: Try Web Audio API with simple tone
    this.tryWebAudioFallback() ||
      // Method 2: Try HTML5 Audio with beep sound
      this.tryHtmlAudioBeep() ||
      // Method 3: Try notification sound
      this.tryNotificationSound() ||
      // Method 4: Console log fallback
      this.logBeepFallback();
  }

  private tryWebAudioFallback(): boolean {
    try {
      if (!this.audioContext) {
        this.audioContext = new (window.AudioContext || (window as any).webkitAudioContext)();
      }

      const oscillator = this.audioContext.createOscillator();
      const gainNode = this.audioContext.createGain();

      oscillator.connect(gainNode);
      gainNode.connect(this.audioContext.destination);

      oscillator.frequency.setValueAtTime(800, this.audioContext.currentTime);
      oscillator.type = 'square';
      gainNode.gain.setValueAtTime(0.3, this.audioContext.currentTime);

      oscillator.start();
      oscillator.stop(this.audioContext.currentTime + 0.2);

      console.log('🔊 Web Audio fallback played');
      return true;
    } catch (error) {
      console.warn('Web Audio fallback failed:', error);
      return false;
    }
  }

  private tryHtmlAudioBeep(): boolean {
    try {
      // More complete WAV beep sound
      const beepSound = 'data:audio/wav;base64,UklGRnoGAABXQVZFZm10IBAAAAABAAABACAAIQBBAHAAQABBBAAA';
      const audio = new Audio(beepSound);
      audio.volume = 0.7;
      audio.play().then(() => {
        console.log('🔊 HTML Audio beep played');
      }).catch(error => {
        console.warn('HTML Audio play failed:', error);
        return false;
      });
      return true;
    } catch (error) {
      console.warn('HTML Audio beep failed:', error);
      return false;
    }
  }

  private tryNotificationSound(): boolean {
    try {
      // Try browser notification API for sound
      if ('Notification' in window && Notification.permission === 'granted') {
        new Notification('Kitchen Alert', {
          body: 'New order received',
          icon: '/favicon.ico',
          tag: 'kitchen-alert',
          silent: false // This should play a sound
        });
        console.log('🔊 Notification sound attempted');
        return true;
      }
    } catch (error) {
      console.warn('Notification sound failed:', error);
    }
    return false;
  }

  private logBeepFallback(): boolean {
    // Final fallback - just log
    console.log('🔊 BEEP! (Audio fallback - check browser audio settings)');
    console.log('\u0007'); // ASCII bell character
    return true;
  }

  /**
   * Check if buzzer is currently playing
   */
  get isBuzzing(): boolean {
    return this.isPlaying;
  }

  /**
   * Cleanup when service is destroyed
   */
  ngOnDestroy(): void {
    this.stopNewOrderAlert();
    if (this.audioContext) {
      this.audioContext.close();
    }
  }
}