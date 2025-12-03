<template>
  <div class="salary-filter-wrapper">
    
    <!-- Top Labels -->
    <div class="label-row">
      <div class="salary-box">{{ model.min }}</div>
      <div class="separator">–</div>
      <div class="salary-box">{{ model.max }}</div>
    </div>

    <!-- Slider -->
    <div class="slider-container">

      <!-- Track -->
      <div class="track"></div>

      <!-- Blue Range -->
      <div class="range-active" :style="activeRange"></div>

      <!-- Clickable Checkpoints -->
      <div class="checkpoints">
        <div
          v-for="n in tickCount"
          :key="n"
          class="tick clickable"
          :style="{ left: ((n - 1) / (tickCount - 1)) * 100 + '%' }"
          @click="onTickClick(n)"
        ></div>
      </div>

      <!-- Min Slider -->
      <input
        type="range"
        :min="min"
        :max="max"
        :step="step"
        v-model.number="model.min"
        @input="updateMin"
        class="thumb"
      />

      <!-- Max Slider -->
      <input
        type="range"
        :min="min"
        :max="max"
        :step="step"
        v-model.number="model.max"
        @input="updateMax"
        class="thumb"
      />
    </div>

  </div>
</template>

<script setup>
import { reactive, computed, watch } from "vue";

const props = defineProps({
  min: { type: Number, default: 0 },
  max: { type: Number, default: 200000 },
  step: { type: Number, default: 1000 },
  tickCount: { type: Number, default: 6 },
  modelValue: { type: Object, required: true }
});

const emit = defineEmits(["update:modelValue"]);

const model = reactive({
  min: props.modelValue.min,
  max: props.modelValue.max
});

watch(
  () => props.modelValue,
  (val) => {
    if (!val) return;
    model.min = val.min;
    model.max = val.max;
  },
  { deep: true, immediate: true }
);

// Blue range highlight
const activeRange = computed(() => {
  const start = (model.min / props.max) * 100;
  const end = (model.max / props.max) * 100;
  return { left: start + "%", width: end - start + "%" };
});

const updateMin = () => {
  if (model.min > model.max - props.step)
    model.min = model.max - props.step;
  emit("update:modelValue", { ...model });
};

const updateMax = () => {
  if (model.max < model.min + props.step)
    model.max = model.min + props.step;
  emit("update:modelValue", { ...model });
};

// ✔ CLICKABLE CHECKPOINT LOGIC
const onTickClick = (n) => {
  const value = props.min + ((n - 1) / (props.tickCount - 1)) * (props.max - props.min);

  const distMin = Math.abs(value - model.min);
  const distMax = Math.abs(value - model.max);

  // Choose the closer thumb
  if (distMin < distMax) {
    model.min = Math.min(value, model.max - props.step);
  } else {
    model.max = Math.max(value, model.min + props.step);
  }

  emit("update:modelValue", { ...model });
};

watch(
  () => props.modelValue,
  (val) => {
    if (!val) return;
    model.min = val.min;
    model.max = val.max;
  },
  { deep: true, immediate: true }
);

</script>

<style scoped>
.salary-filter-wrapper { width: 100%; }

.label-row {
  display: flex;
  align-items: center;
  margin-bottom: 12px;
}

.salary-box {
  background: white;
  padding: 4px 14px;
  border-radius: 8px;
  border: 1px solid #dcdcdc;
  box-shadow: 0 1px 3px rgba(0,0,0,0.08);
  font-size: 14px;
  font-weight: 600;
}

.separator {
  margin: 0 8px;
  font-size: 20px;
  font-weight: bold;
  color: #555;
}

.slider-container {
  position: relative;
  height: 40px;
}

.track {
  position: absolute;
  left: 0;
  right: 0;
  top: 15px;
  height: 6px;
  background: #aeccfd;
  border-radius: 4px;
}

.range-active {
  position: absolute;
  top: 15px;
  height: 6px;
  background: #4187f7;
  border-radius: 4px;
  z-index: 2;
}


.checkpoints {
  position: absolute;
  top: 14px;
  left: 0;
  right: 0;
  height: 10px;
  z-index: 3;
  pointer-events: none;
}

.tick {
  position: absolute;
  width: 5px;
  height: 5px;
  top: 1px;
  background:  #609dfd;
  border-radius: 5px;
}

.clickable {
  pointer-events: auto;
  cursor: pointer;
}

.thumb {
  top: 8px;
  position: absolute;
  width: 100%;
  background: none;
  pointer-events: none;
  -webkit-appearance: none;
  z-index: 4;
}

.thumb::-webkit-slider-thumb {
  -webkit-appearance: none;
  height: 18px;
  width: 18px;
  border-radius: 50%;
  background:#4c8ffb;
  border: 2px solid #4c8ffb;
  pointer-events: auto;
  box-shadow: 0 2px 4px rgba(0,0,0,0.2);
}

.thumb::-webkit-slider-thumb:active {
  transform: scale(1.1);
}
</style>
