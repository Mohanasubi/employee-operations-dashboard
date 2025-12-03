<template>
  <input
    v-model="store.searchQuery"
    class="search-box"
    placeholder="Search by Name, Dept, or ID..."
    aria-label="Search employees"
  />
</template>

<script setup>
import { watch } from "vue";
import { useEmployeeStore } from "../../store/employeeStore";

const store = useEmployeeStore();


let timer = null;
watch(
  () => store.searchQuery,
  (val) => {
    clearTimeout(timer);
    timer = setTimeout(() => {
      store.pageNumber = 1;
      store.loadEmployees();   //  SEARCHES FULL DB
    }, 350);
  }
);

</script>

<style scoped>
.search-box {
  width: 45%;
  padding: 12px 14px;
  border-radius: 10px;
  border: 1px solid #d4d4d4;
  font-size: 14px;
}
</style>
