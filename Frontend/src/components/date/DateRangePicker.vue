<template>
  <div class="date-range-container">
    <VueDatePicker
      v-model="internal"
      :range="true"
       :start-date="null"
      :enable-time-picker="false"
      :auto-apply="true"
      :partial-range="false"
      :month-change-on-scroll="true"
      :position="'bottom'"
    >
      <template #trigger>
        <div class="inputs-wrapper">
          <input
            class="date-input"
             :value="formatDate(internal?.[0])"
            placeholder="From Date"
            readonly
          />
          <input
            class="date-input"
            :value="formatDate(internal?.[1])"
            placeholder="To Date"
            readonly
          />
        </div>
      </template>
    </VueDatePicker>
  </div>
</template>

<script setup>
import { computed } from "vue";
import { VueDatePicker } from "@vuepic/vue-datepicker";
import "@vuepic/vue-datepicker/dist/main.css";

const props = defineProps({
  modelValue: {
    type: Object,
    default: () => ({ fromDate: null, toDate: null })
  }
});

const emit = defineEmits(["update:modelValue"]);

const internal = computed({
  get() {
    return [
      props.modelValue?.fromDate ? new Date(props.modelValue.fromDate) : null,
      props.modelValue?.toDate ? new Date(props.modelValue.toDate) : null
    ];
  },
  set(val) {
    emit("update:modelValue", {
      fromDate: val?.[0]
        ? val[0].toISOString().substring(0, 10)
        : null,
      toDate: val?.[1]
        ? val[1].toISOString().substring(0, 10)
        : null
    });
  }
});

function formatDate(d) {
  return d ? d.toISOString().substring(0, 10) : "";
}
</script>



<style scoped>
.date-range-container {
  width: 100%;
  position: relative; 
}

.inputs-wrapper {
  display: flex;
  gap: 10px;
}

.date-input {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #d4d4d4;
  border-radius: 8px;
  background: #fff;
  cursor: pointer;
}

/* Selected date (start & end) */
:deep(.dp__active_date) {
  background: #1677ff !important;  /* solid blue */

  border-radius: 8px !important;
}

/* Hover effect on dates */
:deep(.dp__calendar_item:hover) {
  background: #e6f0ff !important;
  border-radius: 8px;
}

/* Range middle (in-between dates) */
:deep(.dp__range_between) {
  background:  #1677ff !important;   /* light blue */
  border-radius: 0 !important;      /* clean rectangular highlight */
}

/* Range start */
:deep(.dp__range_start) {
  background: #1677ff !important;
  border-radius: 8px 0 0 8px !important;
}

/* Range end */
:deep(.dp__range_end) {
  background: #1677ff !important;
  border-radius: 0 8px 8px 0 !important;
}

/* Highlight hovered range preview */
:deep(.dp__range_preview) {
  background: #e6f0ff !important;
}



</style>
