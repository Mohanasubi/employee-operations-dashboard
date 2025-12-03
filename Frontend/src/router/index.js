import { createRouter, createWebHistory } from "vue-router";
import EmployeesPage from "@/pages/EmployeesPage.vue";

export default createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", component: EmployeesPage }
  ]
});
