<template>
  <div
    class="filters-drawer"
    v-if="store.showFilters"
    
    aria-label="Filters drawer"
  >
    <div class="drawer-header">
      <h3>Filters</h3>

      <div style="display:flex; gap:8px; align-items:center">
        <button class="save-view" @click="store.openSaveViewPopup()">
          Save as View
        </button>

        <SaveViewPopup />

        <button class="close-btn" @click="store.toggleFilters()">✕</button>
      </div>
    </div>

    <div class="drawer-section">
      <div class="section-header">
        <span class="section-title">Employee</span>
        <span class="filter-count">{{ store.appliedFilterBadges.length }}</span>
      </div>

      <label class="label" for="dept">Department</label>
      <DepartmentDropdown />

      <label class="label" for="salary">Salary Range</label>
     <SalaryRangeSlider
      v-model="store.filters.salaryRange"
     :min="0"
     :max="200000"
     :step="1000"
     />



      <label class="label" for="fromDate">Joining Date</label>
      <DateRangePicker
       v-model="store.filters.joiningDate"/>
  


      <button class="apply-btn" @click="store.applyFilters()">Apply Filters</button>
      <button class="clr-btn" @click="store.clearFilters()">Clear All Filters</button>
    </div>
  </div>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";
import DepartmentDropdown from "./DepartmentDropdown.vue";
import SaveViewPopup from "./SaveViewPopup.vue";
import DateRangePicker from "../date/DateRangePicker.vue";
import SalaryRangeSlider from "../common/SalaryRangeSlider.vue";

const store = useEmployeeStore();

function updateDateRange({ fromDate, toDate }) {
  store.filters.fromDate = fromDate;
  store.filters.toDate = toDate;
}
</script>

<style scoped>

.filters-drawer {
  position: fixed;
  top: 0;
  right: 0;
  width: 350px;
  height: 100%;
  padding: 22px;
  background: #fff;
  border-left: 1px solid #e6e6e6;
  box-shadow: -3px 0 10px rgba(0, 0, 0, 0.12);
  overflow-y: auto;
  z-index: 999;
}

.drawer-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 22px;
}

.section-header {
  margin-bottom: 14px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.section-title {
  font-size: 17px;
  font-weight: 600;
}

.filter-count {
  background: #333;
  color: white;
  padding: 3px 9px;
  border-radius: 50%;
  font-size: 12px;
}

.label {
  font-weight: 500;
  margin-bottom: 6px;
  display: block;
  font-size: 14px;
}

.salary-row {
  display: flex;
  gap: 12px;
  margin-bottom: 18px;
}

.salary-row input {
  width: 100%;
  padding: 10px 12px;
  border: 1px solid #d4d4d4;
  border-radius: 8px;
  font-size: 14px;
}

.apply-btn,
.clr-btn {
  margin-top: 12px;
  width: 100%;
  padding: 12px;
  border-radius: 8px;
  border: none;
  cursor: pointer;
  font-size: 15px;
}

.apply-btn {
  background: #1677ff;
}

.clr-btn {
  background: #898989;

}

.save-view {
  padding: 7px 10px;
  background: #e9e9e9;
  border-radius: 8px;
  border: none;
  cursor: pointer;
  font-size: 13px;
}

.close-btn {
  background: #f4f4f4;
  border: none;
  border-radius: 50%;
  width: 30px;
  height: 30px;
  font-size: 18px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
}
</style>
