<template>
  <button @click="store.downloadExcel">Download Excel</button>
</template>

<script setup>
import { useEmployeeStore } from "../../store/employeeStore";

const store = useEmployeeStore();
</script>
