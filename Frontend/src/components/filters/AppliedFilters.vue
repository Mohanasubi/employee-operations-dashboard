<template>
  <div
    class="applied-filters-section"
    v-if="store.showAppliedFilters && store.appliedFilterBadges.length > 0"
  >
    <div class="filters-section">
      <i class="fa-solid fa-filter" style="color: #007bff;"></i>
      <span class="title">Filters</span>
      <span class="count">{{store.appliedFilterBadges.length }}</span>

      <span class="title">Applied Filters</span>
      <span
        class="filter-chip"
        v-for="f in store.appliedFilterBadges"
        :key="f"
      >
        {{ f }}
        <i class="fa-solid fa-xmark remove-icon" @click="store.removeFilter(f)"></i>
      </span>
    </div>
  </div>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";
const store = useEmployeeStore();

</script>

<style scoped>
.applied-filters-section {
  background: #ffffff;
  border: 1px solid #e3e7ef;
  border-radius: 10px;
  padding: 14px 18px;
  margin-top: 15px;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.05);
  display: flex;
  gap: 10px;
}

.filters-section {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
  font-size: 15px;
}

.count {
  background: #007bff;
  
  font-size: 12px;
  padding: 2px 7px;
  border-radius: 12px;
}

.filter-chip {
  background: #f0f5ff;
  border: 1px solid #cdd9f5;
  padding: 5px 10px;
  border-radius: 20px;
  font-size: 13px;
  display: flex;
  align-items: center;
  gap: 6px;
  color: #0a2a6b;
}

.filter-chip:hover {
  background: #e4edff;
}

.remove-icon {
  font-size: 14px;
  cursor: pointer;
  color: #444;
}
</style>
