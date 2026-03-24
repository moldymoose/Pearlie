import * as THREE from 'three';

export class Character {
  constructor(scene, camera) {
    this.bubble = document.getElementById('speechBubble');

    this.scene = scene;
    this.camera = camera;

    this.model = null;

    this.raycaster = new THREE.Raycaster();
    this.ndc = new THREE.Vector2();
    this.plane = new THREE.Plane(new THREE.Vector3(0, 0, 1), 0);
    this.target = new THREE.Vector3();

    this.messageQueue = [];
    this.isSpeaking = false;
  }

  // helper function that turns text into a number of seconds to display a message
  getSpeechDuration(text) {
      const words = text.trim().split(/\s+/).length;
      const wpm = 180;

      let duration = (words / wpm) * 60 * 1000;

      const punctuationPause =
        (text.match(/[.,!?]/g) || []).length * 200;

      return Math.max(duration + punctuationPause, 1200);
  }

  showSpeech(text) {
    this.messageQueue.push(text);
    this.processQueue();
  }

  processQueue() {
    if (this.isSpeaking) return;
    if (this.messageQueue.length === 0) return;

    this.isSpeaking = true;

    const text = this.messageQueue.shift();
    const duration = this.getSpeechDuration(text);

    this.bubble.innerText = text;
    this.bubble.style.display = 'block';

    setTimeout(() => {
      this.bubble.style.display = 'none';
      this.isSpeaking = false;
      this.processQueue(); // move to next message
    }, duration);
  }

  setModel(gltf) {
    this.model = gltf.scene;
    this.scene.add(this.model);
    this.model.position.set(0, 0, 0);
  }

  move(leftPercent = 0.5, topPercent = 0.5) {
    this.ndc.x = leftPercent * 2 - 1;
    this.ndc.y = (1 - topPercent) * 2 - 1;

    this.bubble.style.left = `${leftPercent * 100 + 8}%`;

    this.bubble.style.top = `${topPercent * 100 - 20}%`;

    this.bubble.style.transform = "translate(-50%, -100%)";
  }

  update() {
    if (!this.model) return;

    this.raycaster.setFromCamera(this.ndc, this.camera);
    this.raycaster.ray.intersectPlane(this.plane, this.target);

    this.model.position.lerp(this.target, 0.08);
    this.model.lookAt(this.camera.position);
  }

  welcome() {
    this.move(0.5, 0.5);
    this.showSpeech("Hi I'm Pearlie");
    this.showSpeech("Can I help you find a dentist today?");
  }
}