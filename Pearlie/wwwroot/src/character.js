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

    // Animation system
    this.mixer = null;
    this.actions = {};
    this.activeAction = null;
    this.clock = new THREE.Clock();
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

    if (this.actions["Talk"]) {
      this.playAnimation("Talk", true);
    }

    this.bubble.innerText = text;
    this.bubble.style.display = 'block';

    setTimeout(() => {
      this.bubble.style.display = 'none';
      this.isSpeaking = false;

      this.playIdle();
      this.processQueue(); // move to next message
    }, duration);
  }

  setModel(gltf) {
    this.model = gltf.scene;
    this.scene.add(this.model);
    this.model.position.set(0, 0, 0);

    this.mixer = new THREE.AnimationMixer(this.model);

    gltf.animations.forEach((clip) => {
      const action = this.mixer.clipAction(clip);
      this.actions[clip.name] = action;
    });

    // Idle switching on loop boundaries
    this.mixer.addEventListener('loop', (e) => {
      if (!this.isSpeaking && e.action === this.activeAction) {
        this.trySwitchIdle();
      }
    });

    this.playIdle();
  }

  playAnimation(name, loop = true) {
    const next = this.actions[name];
    if (!next) return;

    if (this.activeAction === next) return;

    next.reset();

    next.setLoop(
      loop ? THREE.LoopRepeat : THREE.LoopOnce,
      loop ? Infinity : 1
    );

    next.clampWhenFinished = !loop;

    next.fadeIn(0.3);
    next.play();

    if (this.activeAction) {
      this.activeAction.fadeOut(0.3);
    }

    this.activeAction = next;

    if (!loop) {
      const currentAction = next;

      const onFinish = (e) => {
        if (e.action !== currentAction) return;

        this.mixer.removeEventListener('finished', onFinish);

        if (!this.isSpeaking) {
          this.playIdle();
        }
      };

      this.mixer.addEventListener('finished', onFinish);
    }
  }

  playIdle() {
    const idleAnimations = Object.keys(this.actions).filter(name =>
      name.startsWith("Idle")
    );

    if (idleAnimations.length === 0) return;

    const random =
      idleAnimations[Math.floor(Math.random() * idleAnimations.length)];

    this.playAnimation(random, true);
  }

  trySwitchIdle() {
    const idleAnimations = Object.keys(this.actions).filter(name =>
      name.startsWith("Idle")
    );

    if (idleAnimations.length <= 1) return;

    // chance to switch per loop
    const shouldSwitch = Math.random() < 0.3;
    if (!shouldSwitch) return;

    let nextName;

    do {
      nextName =
        idleAnimations[Math.floor(Math.random() * idleAnimations.length)];
    } while (this.actions[nextName] === this.activeAction);

    this.playAnimation(nextName, true);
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

    const delta = Math.min(this.clock.getDelta(), 0.033);
    if (this.mixer) this.mixer.update(delta);

    this.raycaster.setFromCamera(this.ndc, this.camera);
    this.raycaster.ray.intersectPlane(this.plane, this.target);

    this.model.position.lerp(this.target, 0.08);
    this.model.lookAt(this.camera.position);
  }

  welcome() {
    this.move(0.5, 0.5);

    const intro = this.actions["Intro"];

    if (intro) {
      this.playAnimation("Intro", false);

      const currentAction = intro;

      const onIntroDone = (e) => {
        if (e.action !== currentAction) return;

        this.mixer.removeEventListener('finished', onIntroDone);

        this.playIdle();

        this.showSpeech("Hi I'm Pearlie");
        this.showSpeech("Can I help you find a dentist today?");
      };

      this.mixer.addEventListener('finished', onIntroDone);
    } else {
      this.playIdle();
      this.showSpeech("Hi I'm Pearlie");
      this.showSpeech("Can I help you find a dentist today?");
    }
  }

  wave() {
    this.playAnimation("Wave", false);
  }
}